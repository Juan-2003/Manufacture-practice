using manufacture_practice.Model.Enums;
namespace manufacture_practice.Model.DTO.Wip
{
    public record WipRequestDTO(
        string SerialNumber,
        string WorkOrder,
        int CustomerId,
        string PartNumber,
        Operation Operation,
        Status Status,
        bool Enabled,
        string UpdatedBy
    );
}