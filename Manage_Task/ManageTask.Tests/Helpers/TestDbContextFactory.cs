using ManageTask.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ManageTask.Tests.Helpers
{
    public class TestDbContextFactory
    {
        /// <summary>
        /// Create InMemory database for testing
        /// </summary>
        public static TaskManagementDbContext CreateInMemoryDbContext(string databaseName = "TestDb")
        {
            var options = new DbContextOptionsBuilder<TaskManagementDbContext>()
                .UseInMemoryDatabase(databaseName: databaseName)
                .Options;

            var context = new TaskManagementDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        /// <summary>
        /// Create SQLite database for testing
        /// </summary>
        public static TaskManagementDbContext CreateSqliteDbContext()
        {
            var options = new DbContextOptionsBuilder<TaskManagementDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            var context = new TaskManagementDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();
            return context;
        }
    }
}
