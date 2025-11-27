using ManageTask.Application.DTOs;
using ManageTask.Application.Interfaces;
using ManageTask.Application.Models;
using ManageTask.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ManageTask.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<TaskService> _logger;

        public TaskService(IUnitOfWork unitOfWork, ILogger<TaskService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<TaskDto>> GetTasksAsync(int userId, bool isAdmin, TaskQueryDto query)
        {
            IEnumerable<Domain.Entities.Task> tasks;

            if (isAdmin)
            {
                tasks = await _unitOfWork.Tasks.GetAllAsync();
                _logger.LogInformation("Admin retrieved all tasks");
            }
            else
            {
                tasks = await _unitOfWork.Tasks.GetTasksByUserIdAsync(userId);
                _logger.LogInformation("User {UserId} retrieved their tasks", userId);
            }

            // Filter by status
            tasks = query.Status switch
            {
                TaskStatusFilter.Completed => tasks.Where(t => t.IsCompleted),
                TaskStatusFilter.Pending => tasks.Where(t => !t.IsCompleted),
                _ => tasks
            };

            // Sort
            tasks = query.SortBy switch
            {
                TaskSortBy.DueDate => query.SortOrder == SortOrder.Asc
                    ? tasks.OrderBy(t => t.DueDate ?? DateTime.MaxValue)
                    : tasks.OrderByDescending(t => t.DueDate ?? DateTime.MinValue),
                _ => query.SortOrder == SortOrder.Asc
                    ? tasks.OrderBy(t => t.CreatedAt)
                    : tasks.OrderByDescending(t => t.CreatedAt)
            };

            var totalCount = tasks.Count();

            // Apply pagination
            var pagedTasks = tasks
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    DueDate = t.DueDate,
                    UserId = t.UserId
                })
                .ToList();

            var result = new PagedResult<TaskDto>(pagedTasks, query.Page, query.PageSize, totalCount);

            _logger.LogInformation("Retrieved {Count} tasks (Page {Page}/{TotalPages})",
                pagedTasks.Count, result.Page, result.TotalPages);

            return result;
        }

        public async Task<TaskDto> GetTaskByIdAsync(int taskId, int userId, bool isAdmin)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);

            if (task == null)
            {
                throw new KeyNotFoundException($"Task with ID {taskId} not found");
            }

            // Authorization check
            if (!isAdmin && task.UserId != userId)
            {
                _logger.LogWarning("User {UserId} attempted to access task {TaskId} belonging to user {OwnerId}",
                    userId, task.Id, task.UserId);
                throw new UnauthorizedAccessException("You don't have permission to access this task");
            }

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                DueDate = task.DueDate,
                UserId = task.UserId
            };
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto, int userId)
        {
            var task = new Domain.Entities.Task
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                DueDate = createTaskDto.DueDate,
                UserId = userId,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User {UserId} created task {TaskId}", userId, task.Id);

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                DueDate = task.DueDate,
                UserId = task.UserId
            };
        }

        public async Task UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto, int userId, bool isAdmin)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException($"Task with ID {taskId} not found");
            }

            // Authorization check
            if (!isAdmin && task.UserId != userId)
            {
                _logger.LogWarning("User {UserId} attempted to update task {TaskId} belonging to user {OwnerId}",
                    userId, task.Id, task.UserId);
                throw new UnauthorizedAccessException("You don't have permission to update this task");
            }

            if (!string.IsNullOrEmpty(updateTaskDto.Title))
                task.Title = updateTaskDto.Title;

            if (updateTaskDto.Description != null)
                task.Description = updateTaskDto.Description;

            if (updateTaskDto.IsCompleted.HasValue)
                task.IsCompleted = updateTaskDto.IsCompleted.Value;

            if (updateTaskDto.DueDate.HasValue)
                task.DueDate = updateTaskDto.DueDate;

            task.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task {TaskId} updated successfully", taskId);
        }

        public async Task DeleteTaskAsync(int taskId, int userId, bool isAdmin)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException($"Task with ID {taskId} not found");
            }

            // Authorization check
            if (!isAdmin && task.UserId != userId)
            {
                _logger.LogWarning("User {UserId} attempted to delete task {TaskId} belonging to user {OwnerId}",
                    userId, task.Id, task.UserId);
                throw new UnauthorizedAccessException("You don't have permission to delete this task");
            }

            await _unitOfWork.Tasks.DeleteAsync(task);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Task {TaskId} deleted successfully", taskId);
        }
    }
}
