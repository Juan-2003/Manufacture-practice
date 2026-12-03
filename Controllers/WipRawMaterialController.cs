using manufacture_practice.Model.DTO.RawMaterial;
using manufacture_practice.Model.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace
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

        [HttpGet]
        public async Task<IActionResult> GetMaterialsByWipId(int id)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<IActionResult> AssignMaterialToWip(WipRawMaterialRequestDTO assignRequest)
        {
            return Ok(await _wipRawMaterialService.AssignMaterialToWip(assignRequest));
        }
       
        [HttpPut]
        public async Task<IActionResult> UpdatedMaterialQuantity(WipRawMaterialRequestDTO request)
        {
            throw new NotImplementedException();
            
        }
       

    }
}
