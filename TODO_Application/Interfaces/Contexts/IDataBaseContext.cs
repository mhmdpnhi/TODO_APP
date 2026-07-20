using Microsoft.EntityFrameworkCore;
using TODO_Domain.Task;

namespace TODO_Application.Interfaces.Contexts
{
    public interface IDataBaseContext
    {
        public DbSet<ToDoTask> Tasks { get; set; }

        int SaveChanges(bool acceptAllChangesOnSuccess);
        int SaveChanges();
        Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = new CancellationToken());
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken());
    }
}
