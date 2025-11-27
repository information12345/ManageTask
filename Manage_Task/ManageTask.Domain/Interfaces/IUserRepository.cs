using ManageTask.Domain.Entities;

namespace ManageTask.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetUserWithTasksAsync(int userId);
    }
}
