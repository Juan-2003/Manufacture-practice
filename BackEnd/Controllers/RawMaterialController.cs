using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using manufacture_practice.Model.Interfaces;
using manufacture_practice.Model.DTO.Customer;
using manufacture_practice.Model.DTO.RawMaterial;
using manufacture_practice.Model.Enums;

namespace manufacture_practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RawMaterialController : ControllerBase
    {

        private readonly IRawMaterialService _rawMaterialService;

        public RawMaterialController(IRawMaterialService rawMaterialService)
        {
            _rawMaterialService = rawMaterialService;
        }

        /// <summary>
        /// Retrieves all enabled Raw Materials
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllRawMaterials")]
        public async Task<IActionResult> GetAllRawMaterials()
        {
            return Ok(await _rawMaterialService.GetAllAsync());
        }

        /// <summary>
        /// Retrieves a specific Raw Material by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRawMaterialById([FromRoute] int id)
        {
            return Ok(await _rawMaterialService.GetByIdAsync(id));
        }

        /// <summary>
        /// Creates a new Raw Material
        /// </summary>
        /// <param name="raw"></param>
        /// <returns></returns>
        [HttpPost("createRawMaterial")]
        public async Task<IActionResult> CreateRawMaterial(RawMaterialRequestDTO raw)
        {
            var createdRawMaterial = await _rawMaterialService.CreateAsync(raw);
            return CreatedAtAction(nameof(GetRawMaterialById), new { id = createdRawMaterial.Id }, createdRawMaterial);
        }

        /// <summary>
        /// Updates informacion of an existent raw material
        /// </summary>
        /// <param name="id"></param>
        /// <param name="raw"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRawMaterial([FromRoute] int id, RawMaterialRequestDTO raw)
        {
            return Ok(await _rawMaterialService.UpdateAsync(id,raw));
        }

        /// <summary>
        /// Soft delete of a raw material
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRawMaterial([FromRoute] int id)
        {
            var deleted = await _rawMaterialService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }

        /// <summary>
        /// Retrives all the values of UnitOfMeasure enum
        /// </summary>
        /// <returns></returns>
        [HttpGet("getUnitOfMeasureTypes")]
        public IActionResult GetUnitOfMeasureTypes()
        {
            return Ok(Enum.GetNames<UnitOfMeasure>());
        }
    }
}
