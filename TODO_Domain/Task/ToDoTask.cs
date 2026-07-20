using System.ComponentModel.DataAnnotations;
using TODO_Domain.Base;

namespace TODO_Domain.Task
{
    public class ToDoTask : BaseEntity
    {
        public required string Subject { get; set; }
        public required string Description { get; set; }
        public bool IsDone { get; set; } = false;
        public required DateTime DateTime { get; set; }
        public int? Duration { get; set; }
    }
}
