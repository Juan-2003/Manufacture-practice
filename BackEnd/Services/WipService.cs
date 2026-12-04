using manufacture_practice.Data;
using manufacture_practice.Model.Entities;
using Microsoft.EntityFrameworkCore;
using manufacture_practice.Services;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Model.DTO.Wip;
using manufacture_practice.Model.DTO.Customer;
using manufacture_practice.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;

namespace manufacture_practice.Services
{
    public class WipService : IWipService
    {
        private readonly AppDbContext _db;

        public WipService(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Retrieves all the enabled wips including the Customer entity
        /// </summary>
        /// <returns></returns>
        public async Task<List<WipResponseDTO>> GetAllAsync()
        {
            var wips = await _db.Wips.
                    Include(w => w.Customer).
                    Where(w => w.Enabled)
                    .ToListAsync();
                
            return wips.Select(w => w.ToResponse()).ToList();
        }

        /// <summary>
        /// Retrieves the wip and the Customer entity if wip id exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task<WipResponseDTO> GetByIdAsync(int id)
        {
            var wip = await _db.Wips.
                Include(w => w.Customer).
                FirstOrDefaultAsync(c => c.Id == id);

            if(wip == null)
            {
                throw new NotFoundException($"Wip with id: {id} not found");
            }

            return wip.ToResponse();
        }

        /// <summary>
        /// Creates a new Wip if theres not already a wip with the same Serial Number, and also verifies 
        /// that the user id exists.
        /// </summary>
        /// <param name="wip"></param>
        /// <returns></returns>
        /// <exception cref="ConflictException"></exception>

        public async Task<WipResponseDTO> CreateAsync(WipRequestDTO wip)
        {
            var wipAlreadyExist = await _db.Wips
                                    .AnyAsync(w => w.SerialNumber == wip.SerialNumber);
            var customerExist = await _db.Customers
                                    .AnyAsync(c => c.Id == wip.CustomerId);
                                    
            if (wipAlreadyExist)
            {
                throw new ConflictException($"Wip with Serial Number: {wip.SerialNumber}. Already exist");
            }

            if (!customerExist)
            {
                throw new ConflictException($"Customer with id: {wip.CustomerId} does not exist.");
            }

            var customer = await _db.Customers
                                    .FirstOrDefaultAsync(c => c.Id == wip.CustomerId);


            Wip newWip = new Wip(wip);
            newWip.Customer = customer;
            _db.Wips.Add(newWip);
            await _db.SaveChangesAsync();

            return newWip.ToResponse();
        }

        /// <summary>
        /// Updates a wip if its id exists
        /// </summary>
        /// <param name="id"></param>
        /// <param name="wip"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task<WipResponseDTO> UpdateAsync(int id, WipRequestDTO wip)
        {
            Wip wipDB = await _db.Wips
                .Include(w => w.Customer)
                .FirstOrDefaultAsync(w=>w.Id == id);

            if(wipDB == null)
            {
                throw new NotFoundException($"Wip with id: {id} not found");
            }
            
            wipDB.Update(wip);
            await _db.SaveChangesAsync();

            return wipDB.ToResponse();
        }

        /// <summary>
        /// Soft delete. Turn enabled to 'false' if the enabled id exists
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundException"></exception>
        public async Task<bool> Delete(int id)
        {
            var wip = await _db.Wips.FirstOrDefaultAsync(w => w.Id == id);

            if(wip == null)
            {
                throw new NotFoundException($"Wip with id: {id} not found");
            }

            var wipRawMaterial = await _db.WipRawMaterials.Include(w => w.RawMaterial).FirstOrDefaultAsync(w => w.WipId == id);

            if (wipRawMaterial != null)
            {
                throw new ConflictException($"Wip {wip.SerialNumber} serial number is associated with {wipRawMaterial.RawMaterial.PartNumber} part number. Remove this association before deleting it");
            }

            wip.Enabled = false;
            await _db.SaveChangesAsync();   

            return true;
        }
    }
}