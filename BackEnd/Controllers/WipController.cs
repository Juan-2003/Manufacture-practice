using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using manufacture_practice.Model.DTO.Wip;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Model.Enums;

namespace manufacture_practice.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class WipController : ControllerBase
    {

        private readonly IWipService _wipService;

        public WipController(IWipService wipService)
        {
            _wipService = wipService;
        }

        /// <summary>
        /// Retrieves all enabled wips
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllWips")]
        public async Task<IActionResult> GetAllWips()
        {
            return Ok(await _wipService.GetAllAsync());
        }

        /// <summary>
        /// Retrieves a specific Wip by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWipById([FromRoute] int id)
        {
            return Ok(await _wipService.GetByIdAsync(id));
        }

        /// <summary>
        /// Creates a new Wip
        /// </summary>
        /// <param name="wip"></param>
        /// <returns></returns>
        [HttpPost("CreateWip")]
        public async Task<IActionResult> CreateWip(WipRequestDTO wip)
        {
            var createdWip = await _wipService.CreateAsync(wip);
            return CreatedAtAction(nameof(GetWipById), new { id = createdWip.Id }, createdWip);
        }

        /// <summary>
        /// Updates informacion of an existent wip
        /// </summary>
        /// <param name="id"></param>
        /// <param name="wip"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWip([FromRoute] int id, WipRequestDTO wip)
        {
            return Ok(await _wipService.UpdateAsync(id,wip));
        }

        /// <summary>
        /// Soft delete of a wip
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWip([FromRoute] int id)
        {
            var deleted = await _wipService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }

        /// <summary>
        /// Retrives all the values of Operation enum
        /// </summary>
        /// <returns></returns>
        [HttpGet("getOperationTypes")]
        public IActionResult GetOperationTypes()
        {
            return Ok(Enum.GetNames<Operation>());
        }

        /// <summary>
        /// Retrives all the values of Status enum
        /// </summary>
        /// <returns></returns>
        [HttpGet("getStatusTypes")]
        public IActionResult GetStatusTypes()
        {
            return Ok(Enum.GetNames<Status>());
        }
    }
}
