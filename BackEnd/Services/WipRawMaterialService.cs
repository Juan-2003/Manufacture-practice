using manufacture_practice.Data;
using manufacture_practice.Exceptions;
using manufacture_practice.Model.DTO.RawMaterial;
using manufacture_practice.Model.Entities;
using manufacture_practice.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace manufacture_practice.Services
{
    public class WipRawMaterialService : IWipRawMaterialService
    {
         private readonly AppDbContext _db;

        public WipRawMaterialService(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Retrieves a list of WipRawMaterialResponseDTO of enabled wip raw materials
        /// </summary>
        /// <returns></returns>
        public async Task<List<WipRawMaterialResponseDTO>> GetAllWipRawMaterials()
        {
            var wipRawMaterials = await _db.WipRawMaterials
                .Include(w => w.Wip).ThenInclude(wip => wip.Customer)
                .Include(w => w.RawMaterial)
                .ToListAsync();
            return wipRawMaterials.Select(c => c.ToResponse()).ToList();
        }
        
        /// <summary>
        /// Retrieves all the materials associated with a Wip if the assignments exist
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task<List<WipRawMaterialResponseDTO>> GetMaterialsByWipId(int id)
        {
            bool wipExist = await _db.Wips.AnyAsync(w => w.Id == id && w.Enabled);

            if (!wipExist)
            {
                throw new NotFoundException($"Wip record with id: {id} does not exist or it is not enabled");
            }

             var assignments = await _db.WipRawMaterials
                .Include(x => x.Wip).ThenInclude(x => x.Customer)
                .Include(x => x.RawMaterial)
                .Where(x => x.WipId == id)
                .ToListAsync();

            return assignments.Select(a => a.ToResponse()).ToList();
        }

        /// <summary>
        /// Assigns a raw material to a Wip, deducts the quantity used from the inventory and saves the assignment. 
        /// </summary>
        /// <param name="assignRequest"></param>
        /// <returns></returns>
        /// <exception cref="ConflictException"></exception>
        public async Task<WipRawMaterialResponseDTO> AssignMaterialToWip(WipRawMaterialRequestDTO assignRequest)
        {
            if(assignRequest.QuantityUsed <= 0)
            {
                throw new ConflictException("The quantity used must be greater than 0");
            }

            var (wip, rawMaterial) = await ValidateEntitiesIdExist(assignRequest);
            await ValidateEntityIsNotAlreadyAssigned(assignRequest);
            await DeductInventory(assignRequest);
            

            WipRawMaterial newWipRawMaterial = new WipRawMaterial(assignRequest)
            {
                Wip = wip,
                RawMaterial = rawMaterial
            };

            _db.WipRawMaterials.Add(newWipRawMaterial);
            await _db.SaveChangesAsync();

            return newWipRawMaterial.ToResponse();
        }

        /// <summary>
        /// Updates the quantity of a raw material assigned to a Wip, adjusting the inventory by the difference with the previous quantity.
        /// </summary>
        /// <param name="reassignRequest"></param>
        /// <returns></returns>
        /// <exception cref="ConflictException"></exception>
        /// <exception cref="NotFoundException"></exception>
        public async Task<WipRawMaterialResponseDTO> UpdatedMaterialQuantity(WipRawMaterialRequestDTO reassignRequest)
        {
            if(reassignRequest.QuantityUsed <= 0)
            {
                throw new ConflictException("The quantity used must be greater than 0");
            }

            await ValidateEntitiesIdExist(reassignRequest);

            var assignment = await _db.WipRawMaterials
                .Include(a => a.RawMaterial)
                .FirstOrDefaultAsync(a => a.WipId == reassignRequest.WipId && a.RawMaterialId == reassignRequest.RawMaterialId);

            if(assignment == null)
            {
                throw new NotFoundException($"Raw material is not assigned with this Wip");
            }

            int difference = reassignRequest.QuantityUsed - assignment.QuantityUsed;

            if(difference > assignment.RawMaterial.OnHandQty)
            {
                throw new ConflictException(
                    $"Insufficient inventory. Available: {assignment.RawMaterial.OnHandQty}, additional needed: {difference}");
            }

            assignment.RawMaterial.OnHandQty -= difference;
            assignment.QuantityUsed = reassignRequest.QuantityUsed;

            assignment.Updated = DateTime.UtcNow;
            assignment.UpdatedBy = reassignRequest.UpdatedBy;

            assignment.RawMaterial.Updated = DateTime.UtcNow;
            assignment.RawMaterial.UpdatedBy = reassignRequest.UpdatedBy;

            await _db.SaveChangesAsync();

            return assignment.ToResponse();

        }

        /// <summary>
        /// Removes a raw material assignment from a Wip and returns the quantity to the inventory.
        /// </summary>
        /// <param name="wipId"></param>
        /// <param name="rawMaterialId"></param>
        /// <param name="updatedBy"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task RemoveMaterialFromWip(int wipId, int rawMaterialId, string updatedBy)
        {

            var assignment = await _db.WipRawMaterials
                .Include(a => a.RawMaterial)
                .FirstOrDefaultAsync(a => a.WipId == wipId && a.RawMaterialId == rawMaterialId);

            if(assignment == null)
            {
                throw new NotFoundException($"Raw material is not assigned with this Wip");
            }

            assignment.RawMaterial.OnHandQty += assignment.QuantityUsed;
            assignment.RawMaterial.Updated = DateTime.UtcNow;
            assignment.RawMaterial.UpdatedBy = updatedBy;

            _db.WipRawMaterials.Remove(assignment);
            await _db.SaveChangesAsync();
            
        }

        /// <summary>
        /// Validates that the Wip and the raw material exist and are enabled.
        /// </summary>
        /// <param name="assignRequest"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        private async Task<(Wip, RawMaterial)> ValidateEntitiesIdExist(WipRawMaterialRequestDTO assignRequest)
        {
            var wip = await _db.Wips
                .Include(w => w.Customer)
                .FirstOrDefaultAsync(w => w.Id == assignRequest.WipId)
                ?? throw new NotFoundException($"Wip {assignRequest.WipId} not found");

            var rawMaterial = await _db.RawMaterials.FindAsync(assignRequest.RawMaterialId)
                ?? throw new NotFoundException($"RawMaterial {assignRequest.RawMaterialId} not found");

            return (wip, rawMaterial);
        }

        /// <summary>
        /// Validates that the raw material is not already assigned to the Wip.
        /// </summary>
        /// <param name="assignRequest"></param>
        /// <returns></returns>
        /// <exception cref="ConflictException"></exception>
        private async Task ValidateEntityIsNotAlreadyAssigned(WipRawMaterialRequestDTO assignRequest)
        {
            bool alreadyAssigned = await _db.WipRawMaterials
                .AnyAsync(x => x.WipId == assignRequest.WipId
                            && x.RawMaterialId == assignRequest.RawMaterialId);

            if (alreadyAssigned)
            {
                throw new ConflictException("This raw material is already assigned to this Wip.");
            }
        }


        /// <summary>
        /// Checks there is enough stock and deducts the quantity used from the raw material inventory.
        /// </summary>
        /// <param name="assignRequest"></param>
        /// <returns></returns>
        /// <exception cref="ConflictException"></exception>
        private async Task DeductInventory(WipRawMaterialRequestDTO assignRequest)
        {
            RawMaterial rawMaterial = await _db.RawMaterials.FirstOrDefaultAsync(r =>r.Id == assignRequest.RawMaterialId);
            if(rawMaterial.OnHandQty < assignRequest.QuantityUsed)
            {
                throw new ConflictException($"Raw material does not have enough materials. Materials quantity: {rawMaterial.OnHandQty}");
            }

            rawMaterial.OnHandQty -= assignRequest.QuantityUsed; 
            rawMaterial.Updated = DateTime.UtcNow;
            rawMaterial.UpdatedBy = assignRequest.UpdatedBy;
        }

        
    }
}