namespace manufacture_practice.Entities.DTO.Customer
{
    public record CustomerResponseDTO(
        int Id,
        string Name,
        string CustomerCode,
        bool Enabled
    );
}