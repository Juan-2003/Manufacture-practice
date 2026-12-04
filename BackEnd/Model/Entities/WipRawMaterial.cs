using System.ComponentModel.DataAnnotations.Schema;
using manufacture_practice.Model.DTO.RawMaterial;
using Microsoft.EntityFrameworkCore;

namespace manufacture_practice.Model.Entities
{
    [Table("wip_raw_material")]
    [PrimaryKey(nameof(WipId), nameof(RawMaterialId))]
    public class WipRawMaterial : AuditableEntity
    {
        public int WipId {get;set;}
        public int RawMaterialId {get;set;}
        public int QuantityUsed {get;set;}

         [ForeignKey(nameof(WipId))]
        public Wip Wip {get;set;}

         [ForeignKey(nameof(RawMaterialId))]
        public RawMaterial RawMaterial {get;set;}

        public WipRawMaterial(){}

        public WipRawMaterial(WipRawMaterialRequestDTO assignRequest)
        {
            WipId = assignRequest.WipId;
            RawMaterialId = assignRequest.RawMaterialId;
            QuantityUsed = assignRequest.QuantityUsed;
            UpdatedBy = assignRequest.UpdatedBy;
            Updated = DateTime.UtcNow;
        }

        public  WipRawMaterialResponseDTO ToResponse() =>
            new(
                Wip.ToResponse(),
                RawMaterial.ToResponse(),
                QuantityUsed,
                UpdatedBy,
                DateOnly.FromDateTime(Updated)
            );

        
    }
}