using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using manufacture_practice.Model.DTO.Wip;
using manufacture_practice.Model.Interfaces;

namespace MyApp.Namespace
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

        [HttpGet("getAllWips")]
        public async Task<IActionResult> GetAllWips()
        {
            return Ok(await _wipService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWipById([FromRoute] int id)
        {
            return Ok(await _wipService.GetByIdAsync(id));
        }

        [HttpPost("CreateWip")]
        public async Task<IActionResult> CreateWip(WipRequestDTO wip)
        {
            var createdWip = await _wipService.CreateAsync(wip);
            return CreatedAtAction(nameof(GetWipById), new { id = createdWip.Id }, createdWip);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWip([FromRoute] int id, WipRequestDTO wip)
        {
            return Ok(await _wipService.UpdateAsync(id,wip));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWip([FromRoute] int id)
        {
            var deleted = await _wipService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
