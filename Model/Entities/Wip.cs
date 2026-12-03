using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using manufacture_practice.Model.DTO.Wip;
using manufacture_practice.Model.Enums;

namespace manufacture_practice.Model.Entities
{
    [Table("wip")]
    public class Wip : AuditableSoftDeleteEntity
    {
        [Key]
        public int Id {get;set;}
        public string SerialNumber {get;set;}
        public string WorkOrder {get;set;}
        public int CustomerId {get;set;}
        public string PartNumber {get;set;}
        public Operation Operation {get;set;}
        public Status Status {get;set;}

        [ForeignKey(nameof(CustomerId))]
        public Customer Customer {get;set;}

        public Wip(){}

        public Wip(WipRequestDTO wip)
        {
            SerialNumber = wip.SerialNumber;
            WorkOrder = wip.WorkOrder;
            CustomerId = wip.CustomerId;
            PartNumber = wip.PartNumber;
            Operation = wip.Operation;
            Status = wip.Status;
            Enabled = wip.Enabled;
            Updated = DateTime.UtcNow;
            UpdatedBy = wip.UpdatedBy;
        }

        public void Update(WipRequestDTO wip)
        {
            SerialNumber = wip.SerialNumber;
            WorkOrder = wip.WorkOrder;
            CustomerId = wip.CustomerId;
            PartNumber = wip.PartNumber;
            Operation = wip.Operation;
            Status = wip.Status;
            Updated = DateTime.UtcNow;
            UpdatedBy = wip.UpdatedBy;
        }

        public WipResponseDTO ToResponse() =>
        new(
            Id,
            SerialNumber,
            WorkOrder,
            CustomerId,
            PartNumber,
            Operation,
            Status,
            Enabled,
            Updated.ToString("yyyy-MM-dd HH:mm:ss"),
            UpdatedBy,
            Customer.ToResponse()
        );
        
    }
}