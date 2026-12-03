namespace manufacture_practice.Model.Entities
{
    public abstract class AuditableEntity
    {
        public DateTime Updated {get;set;}
        public string UpdatedBy {get;set;}
    }
}