namespace manufacture_practice.Model.DTO.Customer
{
    public record CustomerRequestDTO(
        string Name,
        string CustomerCode,
        bool Enabled,
        string UpdatedBy
    );
}