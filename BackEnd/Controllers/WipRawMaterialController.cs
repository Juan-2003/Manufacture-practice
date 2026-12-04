using manufacture_practice.Model.DTO.RawMaterial;
using manufacture_practice.Model.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace manufacture_practice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WipRawMaterialController : ControllerBase
    {

        private readonly IWipRawMaterialService _wipRawMaterialService;

        public WipRawMaterialController(IWipRawMaterialService wipRawMaterialService)
        {
            _wipRawMaterialService = wipRawMaterialService;
        }

        /// <summary>
        /// Retrieves all the records of wip_raw_materials table
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllWipRawMaterials")]
        public async Task<IActionResult> GetAllWipRawMaterials()
        {
            return Ok(await _wipRawMaterialService.GetAllWipRawMaterials());
        }

        /// <summary>
        /// Retrieves all the materials associated with a Wip
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{wipId}")]
        public async Task<IActionResult> GetMaterialsByWipId([FromRoute] int wipId)
        {
            return Ok(await _wipRawMaterialService.GetMaterialsByWipId(wipId));
        }

        /// <summary>
        /// Assigns a raw material to a Wip
        /// </summary>
        /// <param name="assignRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AssignMaterialToWip(WipRawMaterialRequestDTO assignRequest)
        {
            return Ok(await _wipRawMaterialService.AssignMaterialToWip(assignRequest));
        }

        /// <summary>
        /// Updates the quantity of a raw material assigned to a Wip
        /// </summary>
        /// <param name="reassignRequest"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdatedMaterialQuantity(WipRawMaterialRequestDTO reassignRequest)
        {
            return Ok(await _wipRawMaterialService.UpdatedMaterialQuantity(reassignRequest));
            
        }

        /// <summary>
        /// Delete the record from wip_raw_material table and reassign Raw Material OnHandQty
        /// </summary>
        /// <param name="wipId"></param>
        /// <param name="rawMaterialId"></param>
        /// <param name="updatedBy"></param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> RemoveMaterialFromWip([FromQuery] int wipId, [FromQuery] int rawMaterialId, [FromQuery] string updatedBy)
        {
            await _wipRawMaterialService.RemoveMaterialFromWip(wipId, rawMaterialId, updatedBy);
            return NoContent();
            
        }
       

    }
}
