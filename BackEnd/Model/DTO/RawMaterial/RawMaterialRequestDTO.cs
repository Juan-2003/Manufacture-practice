using manufacture_practice.Model.Enums;
namespace manufacture_practice.Model.DTO.RawMaterial
{
    public record RawMaterialRequestDTO(
        string PartNumber,
        string Description,
        int OnHandQty,
        UnitOfMeasure UnitOfMeasure,
        bool Enabled,
        string UpdatedBy
    );
}