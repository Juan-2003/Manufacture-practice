using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using manufacture_practice.Model.DTO.Customer;

namespace manufacture_practice.Model.Entities
{
    [Table("customer")]
    public class Customer : AuditableSoftDeleteEntity
    {
        [Key]
        public int Id {get;set;}
        public string Name {get;set;}
        public string CustomerCode {get;set;}

        public Customer(){}
        public Customer(CustomerRequestDTO customer)
        {
            Name = customer.Name;
            CustomerCode = customer.CustomerCode;
            Enabled = true;
            Updated = DateTime.UtcNow;
            UpdatedBy = customer.UpdatedBy;
        }

        public void Update(CustomerRequestDTO customer)
        {
            Name = customer.Name;
            CustomerCode = customer.CustomerCode;
            Enabled = customer.Enabled;
            Updated = DateTime.UtcNow;
            UpdatedBy = customer.UpdatedBy;
        }

        public CustomerResponseDTO ToResponse()
            => new (Id, Name, CustomerCode, DateOnly.FromDateTime(Updated), UpdatedBy);
    }
}