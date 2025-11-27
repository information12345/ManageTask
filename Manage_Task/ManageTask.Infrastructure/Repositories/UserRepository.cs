using Microsoft.EntityFrameworkCore;
using ManageTask.Domain.Entities;
using ManageTask.Domain.Interfaces;
using ManageTask.Infrastructure.Data;

namespace ManageTask.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(TaskManagementDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserWithTasksAsync(int userId)
        {
            return await _dbSet
                .Include(u => u.Tasks)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}
