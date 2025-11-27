using ManageTask.Application.DTOs;
using ManageTask.Application.Interfaces;
using ManageTask.Application.Services;
using ManageTask.Domain.Entities;
using ManageTask.Domain.Interfaces;
using ManageTask.Infrastructure.Repositories;
using ManageTask.Tests.Helpers;
using Moq;
using TaskEntity = ManageTask.Domain.Entities.Task;

namespace ManageTask.Tests.Services
{
    public class AuthServiceTests : IDisposable
    {
        private readonly Mock<IJwtService> _mockJwtService;
        private readonly IAuthService _authService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly Infrastructure.Data.TaskManagementDbContext _dbContext;

        public AuthServiceTests()
        {
            // Setup InMemory database
            _dbContext = TestDbContextFactory.CreateInMemoryDbContext("AuthServiceTestDb_" + Guid.NewGuid());

            // Setup UnitOfWork
            _unitOfWork = new UnitOfWork(_dbContext);

            // Setup mocks
            _mockJwtService = new Mock<IJwtService>();
            _mockJwtService
                .Setup(x => x.GenerateToken(It.IsAny<User>()))
                .Returns("fake-jwt-token");

            // Create service
            var logger = new Mock<Microsoft.Extensions.Logging.ILogger<AuthService>>();
            _authService = new AuthService(_unitOfWork, _mockJwtService.Object, logger.Object);
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_WithValidData_ShouldCreateUser()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "testuser",
                Email = "test@example.com",
                Password = "Password123",
                Role = "USER"
            };

            // Act
            var result = await _authService.RegisterAsync(registerDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("fake-jwt-token", result.Token);
            Assert.Equal("testuser", result.Username);
            Assert.Equal("test@example.com", result.Email);
            Assert.Equal("USER", result.Role);

            // Verify user was saved to database
            var user = await _unitOfWork.Users.GetByEmailAsync("test@example.com");
            Assert.NotNull(user);
            Assert.Equal("testuser", user.Username);
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_WithDuplicateEmail_ShouldThrowException()
        {
            // Arrange
            var existingUser = new User
            {
                Username = "existing",
                Email = "duplicate@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.USER,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Users.AddAsync(existingUser);
            await _unitOfWork.SaveChangesAsync();

            var registerDto = new RegisterDto
            {
                Username = "newuser",
                Email = "duplicate@example.com",
                Password = "Password123",
                Role = "USER"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _authService.RegisterAsync(registerDto)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_WithDuplicateUsername_ShouldThrowException()
        {
            // Arrange
            var existingUser = new User
            {
                Username = "duplicate",
                Email = "existing@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.USER,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Users.AddAsync(existingUser);
            await _unitOfWork.SaveChangesAsync();

            var registerDto = new RegisterDto
            {
                Username = "duplicate",
                Email = "new@example.com",
                Password = "Password123",
                Role = "USER"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _authService.RegisterAsync(registerDto)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_WithAdminRole_ShouldCreateAdminUser()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "adminuser",
                Email = "admin@example.com",
                Password = "Password123",
                Role = "ADMIN"
            };

            // Act
            var result = await _authService.RegisterAsync(registerDto);

            // Assert
            Assert.Equal("ADMIN", result.Role);
            var user = await _unitOfWork.Users.GetByEmailAsync("admin@example.com");
            Assert.Equal(UserRole.ADMIN, user.Role);
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_WithValidCredentials_ShouldReturnToken()
        {
            // Arrange
            var password = "Password123";
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = UserRole.USER,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var loginDto = new LoginDto
            {
                Email = "test@example.com",
                Password = password
            };

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("fake-jwt-token", result.Token);
            Assert.Equal("testuser", result.Username);
            Assert.Equal("test@example.com", result.Email);
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_WithInvalidEmail_ShouldThrowException()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "nonexistent@example.com",
                Password = "Password123"
            };

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _authService.LoginAsync(loginDto)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_WithInvalidPassword_ShouldThrowException()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword"),
                Role = UserRole.USER,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var loginDto = new LoginDto
            {
                Email = "test@example.com",
                Password = "WrongPassword"
            };

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _authService.LoginAsync(loginDto)
            );
        }

        public void Dispose()
        {
            _dbContext?.Database.EnsureDeleted();
            _dbContext?.Dispose();
        }
    }
}
