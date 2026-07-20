namespace TODO_Common.DTO
{
    public class BaseUpdateRequestInfo
    {
        public ulong Id { get; set; }
    }

    public class BaseUpdateRequestInfo<IdType>
    {
        public required IdType Id { get; set; }
    }

}
