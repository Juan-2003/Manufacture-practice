using manufacture_practice.Model.Entities;
using manufacture_practice.Entities.DTO.Customer;

namespace manufacture_practice.Model.Interfaces
{
    public interface ICustomerService : ICrudMethods<CustomerRequestDTO, CustomerResponseDTO>
    {
        
    }
}