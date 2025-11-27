using ManageTask.Application.DTOs;
using ManageTask.Application.Services;
using ManageTask.Domain.Entities;
using ManageTask.Domain.Interfaces;
using ManageTask.Infrastructure.Repositories;
using ManageTask.Tests.Helpers;
using Moq;
using TaskEntity = ManageTask.Domain.Entities.Task;

namespace ManageTask.Tests.Services
{
    public class TaskServiceTests : IDisposable
    {
        private readonly TaskService _taskService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly Infrastructure.Data.TaskManagementDbContext _dbContext;
        private readonly User _testUser;
        private readonly User _adminUser;

        public TaskServiceTests()
        {
            // Setup InMemory database
            _dbContext = TestDbContextFactory.CreateInMemoryDbContext("TaskServiceTestDb_" + Guid.NewGuid());

            // Setup UnitOfWork
            _unitOfWork = new UnitOfWork(_dbContext);

            // Create service
            var logger = new Mock<Microsoft.Extensions.Logging.ILogger<TaskService>>();
            _taskService = new TaskService(_unitOfWork, logger.Object);

            // Seed test users
            _testUser = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.USER,
                CreatedAt = DateTime.UtcNow
            };

            _adminUser = new User
            {
                Username = "admin",
                Email = "admin@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.ADMIN,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Users.AddRange(_testUser, _adminUser);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async System.Threading.Tasks.Task CreateTaskAsync_ShouldCreateTask()
        {
            // Arrange
            var createDto = new CreateTaskDto
            {
                Title = "Test Task",
                Description = "Test Description",
                DueDate = DateTime.UtcNow.AddDays(7)
            };

            // Act
            var result = await _taskService.CreateTaskAsync(createDto, _testUser.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
            Assert.Equal("Test Description", result.Description);
            Assert.Equal(_testUser.Id, result.UserId);
            Assert.False(result.IsCompleted);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTasksAsync_ForUser_ShouldReturnOnlyUserTasks()
        {
            // Arrange
            var userTask = new TaskEntity
            {
                Title = "User Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };

            var otherUserTask = new TaskEntity
            {
                Title = "Other User Task",
                UserId = _adminUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };

            await _unitOfWork.Tasks.AddAsync(userTask);
            await _unitOfWork.Tasks.AddAsync(otherUserTask);
            await _unitOfWork.SaveChangesAsync();

            var query = new TaskQueryDto { Page = 1, PageSize = 10 };

            // Act
            var result = await _taskService.GetTasksAsync(_testUser.Id, isAdmin: false, query);

            // Assert
            Assert.Single(result.Items);
            Assert.Equal("User Task", result.Items.First().Title);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTasksAsync_ForAdmin_ShouldReturnAllTasks()
        {
            // Arrange
            var userTask = new TaskEntity
            {
                Title = "User Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };

            var adminTask = new TaskEntity
            {
                Title = "Admin Task",
                UserId = _adminUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };

            await _unitOfWork.Tasks.AddAsync(userTask);
            await _unitOfWork.Tasks.AddAsync(adminTask);
            await _unitOfWork.SaveChangesAsync();

            var query = new TaskQueryDto { Page = 1, PageSize = 10 };

            // Act
            var result = await _taskService.GetTasksAsync(_adminUser.Id, isAdmin: true, query);

            // Assert
            Assert.Equal(2, result.Items.Count());
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTasksAsync_WithStatusFilter_ShouldFilterCorrectly()
        {
            // Arrange
            var completedTask = new TaskEntity
            {
                Title = "Completed Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = true
            };

            var pendingTask = new TaskEntity
            {
                Title = "Pending Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };

            await _unitOfWork.Tasks.AddAsync(completedTask);
            await _unitOfWork.Tasks.AddAsync(pendingTask);
            await _unitOfWork.SaveChangesAsync();

            var query = new TaskQueryDto
            {
                Page = 1,
                PageSize = 10,
                Status = TaskStatusFilter.Completed
            };

            // Act
            var result = await _taskService.GetTasksAsync(_testUser.Id, isAdmin: false, query);

            // Assert
            Assert.Single(result.Items);
            Assert.True(result.Items.First().IsCompleted);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTasksAsync_WithPagination_ShouldReturnCorrectPage()
        {
            // Arrange
            for (int i = 1; i <= 15; i++)
            {
                await _unitOfWork.Tasks.AddAsync(new TaskEntity
                {
                    Title = $"Task {i}",
                    UserId = _testUser.Id,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-i),
                    IsCompleted = false
                });
            }
            await _unitOfWork.SaveChangesAsync();

            var query = new TaskQueryDto { Page = 2, PageSize = 10 };

            // Act
            var result = await _taskService.GetTasksAsync(_testUser.Id, isAdmin: false, query);

            // Assert
            Assert.Equal(5, result.Items.Count());
            Assert.Equal(15, result.TotalCount);
            Assert.Equal(2, result.TotalPages);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTaskByIdAsync_ForOwner_ShouldReturnTask()
        {
            // Arrange
            var task = new TaskEntity
            {
                Title = "Test Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Act
            var result = await _taskService.GetTaskByIdAsync(task.Id, _testUser.Id, isAdmin: false);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTaskByIdAsync_ForNonOwner_ShouldThrowException()
        {
            // Arrange
            var task = new TaskEntity
            {
                Title = "Test Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _taskService.GetTaskByIdAsync(task.Id, _adminUser.Id, isAdmin: false)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task GetTaskByIdAsync_ForAdmin_ShouldReturnAnyTask()
        {
            // Arrange
            var task = new TaskEntity
            {
                Title = "Test Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Act
            var result = await _taskService.GetTaskByIdAsync(task.Id, _adminUser.Id, isAdmin: true);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateTaskAsync_ForOwner_ShouldUpdateTask()
        {
            // Arrange
            var task = new TaskEntity
            {
                Title = "Original Title",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            var updateDto = new UpdateTaskDto
            {
                Title = "Updated Title",
                IsCompleted = true
            };

            // Act
            await _taskService.UpdateTaskAsync(task.Id, updateDto, _testUser.Id, isAdmin: false);

            // Assert
            var updated = await _unitOfWork.Tasks.GetByIdAsync(task.Id);
            Assert.Equal("Updated Title", updated.Title);
            Assert.True(updated.IsCompleted);
        }

        [Fact]
        public async System.Threading.Tasks.Task UpdateTaskAsync_ForNonOwner_ShouldThrowException()
        {
            // Arrange
            var task = new TaskEntity
            {
                Title = "Test Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            var updateDto = new UpdateTaskDto { Title = "Updated" };

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _taskService.UpdateTaskAsync(task.Id, updateDto, _adminUser.Id, isAdmin: false)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteTaskAsync_ForOwner_ShouldDeleteTask()
        {
            // Arrange
            var task = new TaskEntity
            {
                Title = "Test Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Act
            await _taskService.DeleteTaskAsync(task.Id, _testUser.Id, isAdmin: false);

            // Assert
            var deleted = await _unitOfWork.Tasks.GetByIdAsync(task.Id);
            Assert.Null(deleted);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteTaskAsync_ForAdmin_ShouldDeleteAnyTask()
        {
            // Arrange
            var task = new TaskEntity
            {
                Title = "Test Task",
                UserId = _testUser.Id,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Act
            await _taskService.DeleteTaskAsync(task.Id, _adminUser.Id, isAdmin: true);

            // Assert
            var deleted = await _unitOfWork.Tasks.GetByIdAsync(task.Id);
            Assert.Null(deleted);
        }

        public void Dispose()
        {
            _dbContext?.Database.EnsureDeleted();
            _dbContext?.Dispose();
        }
    }
}


