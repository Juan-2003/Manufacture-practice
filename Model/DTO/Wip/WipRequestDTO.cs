namespace manufacture_practice.Model.DTO.Wip
{
    public record WipRequestDTO(
        string SerialNumber,
        string WorkOrder,
        int CustomerId,
        string PartNumber,
        string Operation,
        string Status,
        bool Enabled,
        string UpdatedBy
    );
}