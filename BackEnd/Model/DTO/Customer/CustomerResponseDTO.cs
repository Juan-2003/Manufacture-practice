namespace manufacture_practice.Model.DTO.Customer
{
    public record CustomerResponseDTO(
        int Id,
        string Name,
        string CustomerCode,
        DateOnly Updated,
        string UpdatedBy
    );
}