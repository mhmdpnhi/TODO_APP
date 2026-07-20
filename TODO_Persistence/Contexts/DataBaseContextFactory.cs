using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TODO_Persistence.Contexts
{
    public class DataBaseContextFactory : IDesignTimeDbContextFactory<DataBaseContext>
    {
        public DataBaseContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataBaseContext>();

            optionsBuilder.UseSqlite("Data Source=todo.db");

            return new DataBaseContext(optionsBuilder.Options);
        }
    }
}
