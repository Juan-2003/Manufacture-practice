using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using manufacture_practice.Model.DTO.RawMaterial;
using manufacture_practice.Model.Enums;
namespace manufacture_practice.Model.Entities
{
    [Table("raw_material")]
    public class RawMaterial : AuditableSoftDeleteEntity
    {
        [Key]
        public int Id {get;set;}
        public string PartNumber {get;set;}
        public string Description {get;set;}
        public int OnHandQty {get;set;}
        public UnitOfMeasure UnitOfMeasure {get;set;}

        public RawMaterial(){}

        public RawMaterial(RawMaterialRequestDTO rawMaterial)
        {
            PartNumber = rawMaterial.PartNumber;
            Description = rawMaterial.Description;
            OnHandQty = rawMaterial.OnHandQty;
            UnitOfMeasure = rawMaterial.UnitOfMeasure;
            Enabled = true;
            Updated = DateTime.UtcNow;
            UpdatedBy = rawMaterial.UpdatedBy;
        }

        public void Update(RawMaterialRequestDTO rawMaterial)
        {
            PartNumber = rawMaterial.PartNumber;
            Description = rawMaterial.Description;
            OnHandQty = rawMaterial.OnHandQty;
            UnitOfMeasure = rawMaterial.UnitOfMeasure;
            Updated = DateTime.UtcNow;
            UpdatedBy = rawMaterial.UpdatedBy;
        }

        public RawMaterialResponseDTO ToResponse() =>
            new(
                Id,
                PartNumber,
                Description,
                OnHandQty,
                UnitOfMeasure,
                Enabled,
                DateOnly.FromDateTime(Updated),
                UpdatedBy
            );
    }
}