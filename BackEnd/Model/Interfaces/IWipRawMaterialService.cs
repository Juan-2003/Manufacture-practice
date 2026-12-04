using manufacture_practice.Model.Entities;
using manufacture_practice.Model.DTO.Customer;
using manufacture_practice.Model.DTO.RawMaterial;

namespace manufacture_practice.Model.Interfaces
{
    public interface IWipRawMaterialService
    {
        Task<List<WipRawMaterialResponseDTO>> GetAllWipRawMaterials();
        Task<WipRawMaterialResponseDTO> AssignMaterialToWip(WipRawMaterialRequestDTO assignRequest);
        Task<List<WipRawMaterialResponseDTO>> GetMaterialsByWipId(int id);
        Task<WipRawMaterialResponseDTO> UpdatedMaterialQuantity(WipRawMaterialRequestDTO assignRequest);
        Task RemoveMaterialFromWip(int wipId, int rawMaterialId, string updatedBy);
    }
}