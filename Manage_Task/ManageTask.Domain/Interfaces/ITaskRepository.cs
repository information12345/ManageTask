namespace ManageTask.Domain.Interfaces
{
    public interface ITaskRepository : IGenericRepository<Entities.Task>
    {
        Task<IEnumerable<Entities.Task>> GetTasksByUserIdAsync(int userId);
    }
}
