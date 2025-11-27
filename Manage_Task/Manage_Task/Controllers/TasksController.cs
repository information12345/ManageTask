using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ManageTask.Application.Interfaces;
using ManageTask.Application.DTOs;
using ManageTask.API.Exceptions;

namespace ManageTask.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : BaseApiController
    {
        private readonly ITaskService _taskService;
        private readonly ILogger<TasksController> _logger;

        public TasksController(ITaskService taskService, ILogger<TasksController> logger)
        {
            _taskService = taskService;
            _logger = logger;
        }

        // GET: api/tasks - Get all tasks with pagination, filtering and sorting
        [HttpGet]
        public async Task<IActionResult> GetAllTasks([FromQuery] TaskQueryDto query)
        {
            ValidateModelState();

            var result = await _taskService.GetTasksAsync(GetCurrentUserId(), IsAdmin(), query);
            return Ok(result, "Tasks retrieved successfully");
        }

        // GET: api/tasks/5 - Get task by ID (Admin: any task, User: own tasks only)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            try
            {
                var taskDto = await _taskService.GetTaskByIdAsync(id, GetCurrentUserId(), IsAdmin());
                return Ok(taskDto, "Task retrieved successfully");
            }
            catch (KeyNotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new ForbiddenException(ex.Message);
            }
        }

        // POST: api/tasks - Create new task for current user
        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskDto createTaskDto)
        {
            ValidateModelState();

            var taskDto = await _taskService.CreateTaskAsync(createTaskDto, GetCurrentUserId());
            return Created(taskDto, "Task created successfully");
        }

        // PUT: api/tasks/5 - Update task (Admin: any task, User: own tasks only)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto updateTaskDto)
        {
            ValidateModelState();

            try
            {
                await _taskService.UpdateTaskAsync(id, updateTaskDto, GetCurrentUserId(), IsAdmin());
                return NoContent("Task updated successfully");
            }
            catch (KeyNotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new ForbiddenException(ex.Message);
            }
        }

        // DELETE: api/tasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            try
            {
                await _taskService.DeleteTaskAsync(id, GetCurrentUserId(), IsAdmin());
                return NoContent("Task deleted successfully");
            }
            catch (KeyNotFoundException ex)
            {
                throw new NotFoundException(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new ForbiddenException(ex.Message);
            }
        }
    }
}
