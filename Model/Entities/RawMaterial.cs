using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using manufacture_practice.Model.Enums;
namespace manufacture_practice.Model.Entities
{
    [Table("Raw_material")]
    public class RawMaterial : AuditableEntity
    {
        [Key]
        public int Id {get;set;}
        public string PartNumber {get;set;}
        public string Description {get;set;}
        public int OnHandQty {get;set;}
        public UnitOfMeasure UnitOfMeasure {get;set;}
    }
}