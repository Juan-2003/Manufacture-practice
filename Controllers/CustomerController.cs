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
            return Ok(await _customerService.CreateAsync(customer));
        }

        [HttpPut, ActionName("UpdateCustomer")]
        public IActionResult UpdateCustomer()
        {
            
            return Ok();
        }

        [HttpPatch, ActionName("UpdateCustomers")]
        public IActionResult UpdateCustomers()
        {
            
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> UpdateCustomer([FromRoute] int id)
        {
            return Ok(await _customerService.Delete(id));
        }
    }
}
