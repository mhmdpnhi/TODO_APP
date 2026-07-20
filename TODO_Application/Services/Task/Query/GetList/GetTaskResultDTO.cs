using System.ComponentModel.DataAnnotations;

namespace TODO_Application.Services.Task.Query.GetList
{
    public class GetTaskResultDTO
    {
        public required ulong Id { get; set; }
        public required string Subject { get; set; }
        public required string Description { get; set; }
        public required bool IsDone { get; set; } = false;
        public required DateTime DateTime { get; set; }
        public int? Duration { get; set; }
    }
}
