using manufacture_practice.Model.Entities;
using manufacture_practice.Model.DTO.Customer;
using manufacture_practice.Model.Enums;
namespace manufacture_practice.Model.DTO.Wip
{
    public record WipResponseDTO(
        int Id,
        string SerialNumber,
        string WorkOrder,
        int CustomerId,
        string PartNumber,
        Operation Operation,
        Status Status,
        bool Enabled,
        DateOnly Updated,
        string UpdatedBy,
        CustomerResponseDTO Customer
    );
}