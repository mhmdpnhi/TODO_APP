using TODO_Common.DTO;

namespace TODO_Application.Services.Task.Command.Update
{
    public class UpdateTaskRequestInfo : BaseUpdateRequestInfo<ulong>
    {
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public bool? IsDone { get; set; } = false;
        public DateTime? DateTime { get; set; }
        public int? Duration { get; set; }
    }
}
