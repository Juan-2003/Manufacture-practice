using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace manufacture_practice.Model.Entities
{
    [Table("Wip")]
    public class Wip : AuditableEntity
    {
        [Key]
        public int Id {get;set;}
        public string SerialNumber {get;set;}
        public string WorkOrder {get;set;}
        public int CustomerId {get;set;}
        public string PartNumber {get;set;}
        public string Operation {get;set;}
        public string Status {get;set;}

        [ForeignKey(nameof(CustomerId))]
        public Customer customer {get;set;}
        
    }
}