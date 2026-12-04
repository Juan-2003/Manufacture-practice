using manufacture_practice.Model.DTO.Wip;

namespace manufacture_practice.Model.DTO.RawMaterial
{
    public record WipRawMaterialResponseDTO(
        WipResponseDTO Wip,
        RawMaterialResponseDTO RawMaterial,
        int QuantityUsed,
        string UpdatedBy,
        DateOnly Updated
    );
}