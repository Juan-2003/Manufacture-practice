using manufacture_practice.Model.Enums;
namespace manufacture_practice.Model.DTO.RawMaterial
{
    public record RawMaterialResponseDTO(
        int Id,
        string PartNumber,
        string Description,
        int OnHandQty,
        UnitOfMeasure UnitOfMeasure,
        bool Enabled,
        DateOnly Updated,
        string UpdatedBy
    );
}