using manufacture_practice.Data;
using manufacture_practice.Model.Entities;
using Microsoft.EntityFrameworkCore;
using manufacture_practice.Services;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Model.DTO.Customer;
using manufacture_practice.Exceptions;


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

            if(customer == null)
            {
                throw new NotFoundException($"Customer with id: {id} not found");
            }

            return ToResponse(customer);
        }

        public async Task<CustomerResponseDTO> CreateAsync(CustomerRequestDTO customer)
        {
            var customerAlreadyExist = await _db.Customers
                                    .AnyAsync(c => c.CustomerCode == customer.CustomerCode);
            if (customerAlreadyExist)
            {
                throw new ConflictException($"Customer with customer code: {customer.CustomerCode}. Already exist");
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
                throw new NotFoundException($"Customer with id: {id} not found");
            }

            customerDB.Update(customer);
            await _db.SaveChangesAsync();

            return ToResponse(customerDB);
        }
        public async Task<bool> Delete(int id)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);

            if(customer == null)
            {
                throw new NotFoundException($"Customer with id: {id} not found");
            }

            customer.Enabled = false;
            await _db.SaveChangesAsync();   

            return true;
        }

        private CustomerResponseDTO ToResponse(Customer customer)
                     => new (customer.Id, customer.Name, customer.CustomerCode, customer.Enabled);

       
    }
}