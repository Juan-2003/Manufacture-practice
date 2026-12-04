using manufacture_practice.Data;
using manufacture_practice.Exceptions;
using manufacture_practice.Model.DTO.RawMaterial;
using manufacture_practice.Model.Entities;
using manufacture_practice.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace manufacture_practice.Services
{
    public class RawMaterialService : IRawMaterialService
    {
        private readonly AppDbContext _db;

        public RawMaterialService(AppDbContext db)
        {
            _db = db;
        }
        
        /// <summary>
        /// Retrieves a list of RawMaterialResponseDTO of enabled raw materials
        /// </summary>
        /// <returns></returns>
        public async Task<List<RawMaterialResponseDTO>> GetAllAsync()
        {
            var rawsMaterials = await _db.RawMaterials.
                        Where(r => r.Enabled)
                        .ToListAsync();
                
            return rawsMaterials.Select(r => r.ToResponse()).ToList();
        }

        /// <summary>
        /// Retrieves the raw material if its id exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task<RawMaterialResponseDTO> GetByIdAsync(int id)
        {
            var rawMaterial = await _db.RawMaterials.
                FirstOrDefaultAsync(c => c.Id == id);

            if(rawMaterial == null)
            {
                throw new NotFoundException($"Wip with id: {id} not found");
            }

            return rawMaterial.ToResponse();
        }

        /// <summary>
        /// Creates a new raw material if it does not already exists
        /// </summary>
        /// <param name="raw"></param>
        /// <returns></returns>
        /// <exception cref="ConflictException"></exception>
        public async Task<RawMaterialResponseDTO> CreateAsync(RawMaterialRequestDTO raw)
        {
            var partNumberAlreadyExist = await _db.RawMaterials.AnyAsync(r => r.PartNumber == raw.PartNumber);

            if (partNumberAlreadyExist)
            {
                throw new ConflictException($"Raw Material with Part Number: {raw.PartNumber}. Already exist"); 
            }

            RawMaterial newRaw = new RawMaterial(raw);
            _db.Add(newRaw);
            await _db.SaveChangesAsync();

            return newRaw.ToResponse();
        }

        /// <summary>
        ///Uupdates the information of a raw material if its id exists
        /// </summary>
        /// <param name="id"></param>
        /// <param name="raw"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task<RawMaterialResponseDTO> UpdateAsync(int id, RawMaterialRequestDTO raw)
        {
            RawMaterial rawDB = await _db.RawMaterials.FirstOrDefaultAsync(r=>r.Id == id);

            if(rawDB == null)
            {
                throw new NotFoundException($"Customer with id: {id} not found");
            }

            rawDB.Update(raw);
            await _db.SaveChangesAsync();

            return rawDB.ToResponse();
        }

        /// <summary>
        /// Soft delete. Turn enabled to 'false' if the raw material id exists.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task<bool> Delete(int id)
        {
            var raw = await _db.RawMaterials.FirstOrDefaultAsync(r => r.Id == id);

            if(raw == null)
            {
                throw new NotFoundException($"Raw Material with id: {id} not found");
            }

            var wipRawMaterial = await _db.WipRawMaterials.Include(r => r.Wip).FirstOrDefaultAsync(r => r.RawMaterialId == id);

            if (wipRawMaterial != null)
            {
                throw new ConflictException($"{raw.PartNumber} part number is associated with Wip {wipRawMaterial.Wip.SerialNumber} serial number. Remove this association before deleting it");
            }

            raw.Enabled = false;
            await _db.SaveChangesAsync();
            return true;
        }
    }
}