using manufacture_practice.Data;
using manufacture_practice.Model.Entities;
using Microsoft.EntityFrameworkCore;
using manufacture_practice.Services;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Entities.DTO.Customer;


namespace manufacture_practice.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _db;

        public CustomerService(AppDbContext db)
        {
            _db = db;
        }
        public async Task<List<CustomerResponseDTO>> GetAllAsync()
        {
            var customers = await _db.Customers.
                    Where(c => c.Enabled)
                    .ToListAsync();
            return customers.Select(ToResponse).ToList();
        }
        public async Task<CustomerResponseDTO> GetByIdAsync(int id)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if(customer == null) return null;

            return ToResponse(customer);
        }

        public async Task<CustomerResponseDTO> CreateAsync(CustomerRequestDTO customer)
        {
            var customerAlreadyExist = await _db.Customers
                                    .AnyAsync(c => c.CustomerCode == customer.CustomerCode);
            if (customerAlreadyExist)
            {
                throw new Exception($"Customer with customer code: {customer.CustomerCode}. Already exist");
            }

            Customer newCustomer = new Customer(customer);
            _db.Customers.Add(newCustomer);
            await _db.SaveChangesAsync();

            return ToResponse(newCustomer);
        }
        public async Task<CustomerResponseDTO> UpdateAsync(int id, CustomerRequestDTO customer)
        {
            Customer customerDB = await _db.Customers.FirstOrDefaultAsync(c=>c.Id == id);

            if(customerDB == null)
            {
                throw new Exception($"Customer with id: {id} not found");
            }

            customerDB.Update(customer);
            await _db.SaveChangesAsync();

            return ToResponse(customerDB);
        }
        public async Task<bool> Delete(int id)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if(customer == null) return false;

            _db.Remove(customer);
            await _db.SaveChangesAsync();   

            return true;
        }

        private CustomerResponseDTO ToResponse(Customer customer)
                     => new (customer.Id, customer.Name, customer.CustomerCode, customer.Enabled);

       
    }
}