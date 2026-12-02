namespace manufacture_practice.Entities.DTO.Customer
{
    public record CustomerRequestDTO(
        string Name,
        string CustomerCode,
        string UpdatedBy
    );
}