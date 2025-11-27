using Microsoft.EntityFrameworkCore;
using ManageTask.Domain.Interfaces;
using ManageTask.Infrastructure.Data;

namespace ManageTask.Infrastructure.Repositories
{
    public class TaskRepository : GenericRepository<Domain.Entities.Task>, ITaskRepository
    {
        public TaskRepository(TaskManagementDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Domain.Entities.Task>> GetTasksByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }
    }
}
