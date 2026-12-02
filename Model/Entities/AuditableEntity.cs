namespace manufacture_practice.Model.Entities
{
    public abstract class AuditableEntity
    {
        public bool Enabled {get;set;} = true;
        public DateTime Updated {get;set;}
        public string UpdatedBy {get;set;}
    }
}