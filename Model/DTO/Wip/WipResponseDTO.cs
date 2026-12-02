using manufacture_practice.Model.Entities;
using manufacture_practice.Model.DTO.Customer;
namespace manufacture_practice.Model.DTO.Wip
{
    public record WipResponseDTO(
        int Id,
        string SerialNumber,
        string WorkOrder,
        int CustomerId,
        string PartNumber,
        string Operation,
        string Status,
        bool Enabled,
        string Updated,
        string UpdatedBy,
        CustomerResponseDTO Customer
    );
}