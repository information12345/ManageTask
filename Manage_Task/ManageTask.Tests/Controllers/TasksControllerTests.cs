using ManageTask.API.Controllers;
using ManageTask.Application.DTOs;
using ManageTask.Application.Interfaces;
using ManageTask.Application.Models;
using ManageTask.API.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace ManageTask.Tests.Controllers
{
    public class TasksControllerTests
    {
        private readonly Mock<ITaskService> _mockTaskService;
        private readonly Mock<ILogger<TasksController>> _mockLogger;
        private readonly TasksController _controller;
        private readonly int _userId = 1;
        private readonly int _adminId = 2;

        public TasksControllerTests()
        {
            _mockTaskService = new Mock<ITaskService>();
            _mockLogger = new Mock<ILogger<TasksController>>();
            _controller = new TasksController(_mockTaskService.Object, _mockLogger.Object);

            // Setup user claims for authorization
            SetupUserClaims(_userId, "USER");
        }

        private void SetupUserClaims(int userId, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim("sub", userId.ToString()),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };
        }

        [Fact]
        public async System.Threading.Tasks.Task GetAllTasks_ReturnsPagedResult()
        {
            // Arrange
            var query = new TaskQueryDto { Page = 1, PageSize = 10 };
            var tasks = new List<TaskDto>
            {
                new TaskDto { Id = 1, Title = "Task 1", UserId = _userId },
                new TaskDto { Id = 2, Title = "Task 2", UserId = _userId }
            };
            var pagedResult = new PagedResult<TaskDto>(tasks, 1, 10, 2);

            _mockTaskService
                .Setup(x => x.GetTasksAsync(_userId, false, query))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetAllTasks(query);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            _mockTaskService.Verify(x => x.GetTasksAsync(_userId, false, query), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTask_WithValidId_ReturnsTask()
        {
            // Arrange
            var taskId = 1;
            var taskDto = new TaskDto { Id = taskId, Title = "Test Task", UserId = _userId };

            _mockTaskService
                .Setup(x => x.GetTaskByIdAsync(taskId, _userId, false))
                .ReturnsAsync(taskDto);

            // Act
            var result = await _controller.GetTask(taskId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            _mockTaskService.Verify(x => x.GetTaskByIdAsync(taskId, _userId, false), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTask_WithInvalidId_ThrowsNotFoundException()
        {
            // Arrange
            var taskId = 999;

            _mockTaskService
                .Setup(x => x.GetTaskByIdAsync(taskId, _userId, false))
                .ThrowsAsync(new KeyNotFoundException($"Task with ID {taskId} not found"));

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(
                async () => await _controller.GetTask(taskId)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTask_AccessingOtherUserTask_ThrowsForbiddenException()
        {
            // Arrange
            var taskId = 1;

            _mockTaskService
                .Setup(x => x.GetTaskByIdAsync(taskId, _userId, false))
                .ThrowsAsync(new UnauthorizedAccessException("You don't have permission"));

            // Act & Assert
            await Assert.ThrowsAsync<ForbiddenException>(
                async () => await _controller.GetTask(taskId)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task CreateTask_WithValidData_ReturnsCreatedTask()
        {
            // Arrange
            var createDto = new CreateTaskDto
            {
                Title = "New Task",
                Description = "Task Description",
                DueDate = DateTime.UtcNow.AddDays(7)
            };

            var createdTask = new TaskDto
            {
                Id = 1,
                Title = createDto.Title,
                Description = createDto.Description,
                DueDate = createDto.DueDate,
                UserId = _userId,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            _mockTaskService
                .Setup(x => x.CreateTaskAsync(createDto, _userId))
                .ReturnsAsync(createdTask);

            // Act
            var result = await _controller.CreateTask(createDto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, objectResult.StatusCode);
            _mockTaskService.Verify(x => x.CreateTaskAsync(createDto, _userId), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateTask_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var taskId = 1;
            var updateDto = new UpdateTaskDto
            {
                Title = "Updated Title",
                IsCompleted = true
            };

            _mockTaskService
                .Setup(x => x.UpdateTaskAsync(taskId, updateDto, _userId, false))
                .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            var result = await _controller.UpdateTask(taskId, updateDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            _mockTaskService.Verify(x => x.UpdateTaskAsync(taskId, updateDto, _userId, false), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateTask_OtherUserTask_ThrowsForbiddenException()
        {
            // Arrange
            var taskId = 1;
            var updateDto = new UpdateTaskDto { Title = "Updated" };

            _mockTaskService
                .Setup(x => x.UpdateTaskAsync(taskId, updateDto, _userId, false))
                .ThrowsAsync(new UnauthorizedAccessException("You don't have permission"));

            // Act & Assert
            await Assert.ThrowsAsync<ForbiddenException>(
                async () => await _controller.UpdateTask(taskId, updateDto)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteTask_WithValidId_ReturnsNoContent()
        {
            // Arrange
            var taskId = 1;

            _mockTaskService
                .Setup(x => x.DeleteTaskAsync(taskId, _userId, false))
                .Returns(System.Threading.Tasks.Task.CompletedTask);

            // Act
            var result = await _controller.DeleteTask(taskId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            _mockTaskService.Verify(x => x.DeleteTaskAsync(taskId, _userId, false), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteTask_OtherUserTask_ThrowsForbiddenException()
        {
            // Arrange
            var taskId = 1;

            _mockTaskService
                .Setup(x => x.DeleteTaskAsync(taskId, _userId, false))
                .ThrowsAsync(new UnauthorizedAccessException("You don't have permission"));

            // Act & Assert
            await Assert.ThrowsAsync<ForbiddenException>(
                async () => await _controller.DeleteTask(taskId)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task GetAllTasks_AsAdmin_ReturnsAllTasks()
        {
            // Arrange
            SetupUserClaims(_adminId, "ADMIN");

            var query = new TaskQueryDto { Page = 1, PageSize = 10 };
            var tasks = new List<TaskDto>
            {
                new TaskDto { Id = 1, Title = "User Task", UserId = _userId },
                new TaskDto { Id = 2, Title = "Admin Task", UserId = _adminId }
            };
            var pagedResult = new PagedResult<TaskDto>(tasks, 1, 10, 2);

            _mockTaskService
                .Setup(x => x.GetTasksAsync(_adminId, true, query))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _controller.GetAllTasks(query);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockTaskService.Verify(x => x.GetTasksAsync(_adminId, true, query), Times.Once);
        }
    }
}
