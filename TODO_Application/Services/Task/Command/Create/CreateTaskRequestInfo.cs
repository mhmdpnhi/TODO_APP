using System.ComponentModel.DataAnnotations;

namespace TODO_Application.Services.Task.Command.Create
{
    public class CreateTaskRequestInfo
    {
        [Required]
        public required string Subject { get; set; }
        [Required]
        public required string Description { get; set; }
        public bool IsDone { get; set; }
        [Required]
        public required DateTime DateTime { get; set; }
        public int? Duration { get; set; }
    }
}
