namespace manufacture_practice.Model.DTO.RawMaterial
{
    public record WipRawMaterialResponseDTO(
        int WipId,
        int RawMaterialId,
        int QuantityUsed,
        string UpdatedBy,
        DateTime Updated
    );
}