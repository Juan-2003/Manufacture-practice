using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace manufacture_practice.Model.Entities
{
    [Table("customer")]
    public class Customer : AuditableEntity
    {
        [Key]
        public int Id {get;set;}
        public string Name {get;set;}
        public string CustomerCode {get;set;}
        
    }
}