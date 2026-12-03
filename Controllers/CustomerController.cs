using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Model.DTO.Customer;

namespace manufacture_practice.Controllers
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

        /// <summary>
        /// Retrieves all enabled customers
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllCustomers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            return Ok(await _customerService.GetAllAsync());
        }

        /// <summary>
        /// Retrieves a specific customer by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer([FromRoute] int id)
        {
            return Ok(await _customerService.GetByIdAsync(id));
        }

        /// <summary>
        /// Creates a new customer
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> CreateCustomer(CustomerRequestDTO customer)
        {
            var createdCustomer = await _customerService.CreateAsync(customer);
            return CreatedAtAction(nameof(GetCustomer), new { id = createdCustomer.Id }, createdCustomer);
        }

        /// <summary>
        /// Updates informacion of an existent customer
        /// </summary>
        /// <param name="id"></param>
        /// <param name="customer"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer([FromRoute] int id, CustomerRequestDTO customer)
        {
            return Ok(await _customerService.UpdateAsync(id,customer));
        }

        /// <summary>
        /// Soft delete of a customer
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer([FromRoute] int id)
        {
            var deleted = await _customerService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
