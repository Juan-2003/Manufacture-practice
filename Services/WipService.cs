using manufacture_practice.Data;
using manufacture_practice.Model.Entities;
using Microsoft.EntityFrameworkCore;
using manufacture_practice.Services;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Model.DTO.Wip;
using manufacture_practice.Model.DTO.Customer;
using manufacture_practice.Exceptions;

namespace manufacture_practice.Services
{
    public class WipService : IWipService
    {
        private readonly AppDbContext _db;

        public WipService(AppDbContext db)
        {
            _db = db;
        }
        public async Task<List<WipResponseDTO>> GetAllAsync()
        {
            var wips = await _db.Wips.
                    Include(w => w.Customer).
                    Where(w => w.Enabled)
                    .ToListAsync();
                
            return wips.Select(ToResponse).ToList();
        }
        public async Task<WipResponseDTO> GetByIdAsync(int id)
        {
            var wip = await _db.Wips.
                Include(w => w.Customer).
                FirstOrDefaultAsync(c => c.Id == id);

            if(wip == null)
            {
                throw new NotFoundException($"Wip with id: {id} not found");
            }

            return ToResponse(wip);
        }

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

            return ToResponse(newWip);
        }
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

            return ToResponse(wipDB);
        }
        public async Task<bool> Delete(int id)
        {
            var wip = await _db.Wips.FirstOrDefaultAsync(w => w.Id == id);

            if(wip == null)
            {
                throw new NotFoundException($"Wip with id: {id} not found");
            }

            wip.Enabled = false;
            await _db.SaveChangesAsync();   

            return true;
        }

       private WipResponseDTO ToResponse(Wip wip) =>
        new(
            wip.Id,
            wip.SerialNumber,
            wip.WorkOrder,
            wip.CustomerId,
            wip.PartNumber,
            wip.Operation,
            wip.Status,
            wip.Enabled,
            wip.Updated.ToString("yyyy-MM-dd HH:mm:ss"),
            wip.UpdatedBy,
            ToResponse(wip.Customer)
        );

        private WipResponseDTO ToResponse(Wip wip, Customer customer) =>
        new(
            wip.Id,
            wip.SerialNumber,
            wip.WorkOrder,
            wip.CustomerId,
            wip.PartNumber,
            wip.Operation,
            wip.Status,
            wip.Enabled,
            wip.Updated.ToString("yyyy-MM-dd HH:mm:ss"),
            wip.UpdatedBy,
            ToResponse(customer)
        );

         private CustomerResponseDTO ToResponse(Customer customer)
                     => new (customer.Id, customer.Name, customer.CustomerCode, customer.Enabled);

       
    }
}