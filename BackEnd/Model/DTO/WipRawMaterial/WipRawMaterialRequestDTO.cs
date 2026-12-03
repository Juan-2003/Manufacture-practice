namespace manufacture_practice.Model.DTO.RawMaterial
{
    public record WipRawMaterialRequestDTO(
        int WipId,
        int RawMaterialId,
        int QuantityUsed,
        string UpdatedBy
    );
}