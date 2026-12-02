using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using manufacture_practice.Entities.DTO.Customer;

namespace manufacture_practice.Model.Entities
{
    [Table("customer")]
    public class Customer : AuditableEntity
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
    }
}