using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Entities.DTO.Customer;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {

        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("getAllCustomers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            return Ok(await _customerService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer([FromRoute] int id)
        {
            return Ok(await _customerService.GetByIdAsync(id));
        }

        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> CreateCustomer(CustomerRequestDTO customer)
        {
            var createdCustomer = await _customerService.CreateAsync(customer);
            return CreatedAtAction(nameof(GetCustomer), new { id = createdCustomer.Id }, createdCustomer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer([FromRoute] int id, CustomerRequestDTO customer)
        {
            return Ok(await _customerService.UpdateAsync(id,customer));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer([FromRoute] int id)
        {
            var deleted = await _customerService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
