namespace manufacture_practice.Model.Entities
{
    public abstract class AuditableSoftDeleteEntity : AuditableEntity
    {
        public bool Enabled { get; set; } = true;
    }
}