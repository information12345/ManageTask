using ManageTask.Application.DTOs;
using ManageTask.Application.Models;

namespace ManageTask.Application.Interfaces
{
    public interface ITaskService
    {
        Task<PagedResult<TaskDto>> GetTasksAsync(int userId, bool isAdmin, TaskQueryDto query);
        Task<TaskDto> GetTaskByIdAsync(int taskId, int userId, bool isAdmin);
        Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto, int userId);
        Task UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto, int userId, bool isAdmin);
        Task DeleteTaskAsync(int taskId, int userId, bool isAdmin);
    }
}
