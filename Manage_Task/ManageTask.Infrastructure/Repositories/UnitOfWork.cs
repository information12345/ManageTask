using ManageTask.Domain.Interfaces;
using ManageTask.Infrastructure.Data;

namespace ManageTask.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaskManagementDbContext _context;
        private IUserRepository? _userRepository;
        private ITaskRepository? _taskRepository;

        public UnitOfWork(TaskManagementDbContext context)
        {
            _context = context;
        }

        public IUserRepository Users
        {
            get
            {
                _userRepository ??= new UserRepository(_context);
                return _userRepository;
            }
        }

        public ITaskRepository Tasks
        {
            get
            {
                _taskRepository ??= new TaskRepository(_context);
                return _taskRepository;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
