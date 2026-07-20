namespace TODO_Domain.Base
{
    public abstract class BaseEntity<TType>
    {
        public TType Id { get; set; } = default!; 
        public required DateTime CreatedDateTime { get; set; } = DateTime.Now;
        public DateTime? UpdatedDateTime { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedDateTime { get; set; }
    }

    public abstract class BaseEntity : BaseEntity<ulong>
    {
    }
}
