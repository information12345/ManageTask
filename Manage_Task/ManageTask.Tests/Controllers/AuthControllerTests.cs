using ManageTask.API.Controllers;
using ManageTask.Application.DTOs;
using ManageTask.Application.Interfaces;
using ManageTask.API.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ManageTask.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly Mock<ILogger<AuthController>> _mockLogger;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _mockAuthService = new Mock<IAuthService>();
            _mockLogger = new Mock<ILogger<AuthController>>();
            _controller = new AuthController(_mockAuthService.Object, _mockLogger.Object);
        }

        [Fact]
        public async System.Threading.Tasks.Task Register_WithValidData_ReturnsCreatedResult()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "testuser",
                Email = "test@example.com",
                Password = "Password123",
                Role = "USER"
            };

            var expectedResponse = new AuthResponseDto
            {
                Token = "fake-token",
                UserId = 1,
                Username = "testuser",
                Email = "test@example.com",
                Role = "USER"
            };

            _mockAuthService
                .Setup(x => x.RegisterAsync(It.IsAny<RegisterDto>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Register(registerDto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, objectResult.StatusCode);
            _mockAuthService.Verify(x => x.RegisterAsync(registerDto), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task Register_WithDuplicateEmail_ThrowsBadRequestException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "testuser",
                Email = "duplicate@example.com",
                Password = "Password123",
                Role = "USER"
            };

            _mockAuthService
                .Setup(x => x.RegisterAsync(It.IsAny<RegisterDto>()))
                .ThrowsAsync(new InvalidOperationException("Email already exists"));

            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(
                async () => await _controller.Register(registerDto)
            );
        }

        [Fact]
        public async System.Threading.Tasks.Task Login_WithValidCredentials_ReturnsOkResult()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "test@example.com",
                Password = "Password123"
            };

            var expectedResponse = new AuthResponseDto
            {
                Token = "fake-token",
                UserId = 1,
                Username = "testuser",
                Email = "test@example.com",
                Role = "USER"
            };

            _mockAuthService
                .Setup(x => x.LoginAsync(It.IsAny<LoginDto>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            _mockAuthService.Verify(x => x.LoginAsync(loginDto), Times.Once);
        }

        [Fact]
        public async System.Threading.Tasks.Task Login_WithInvalidCredentials_ThrowsUnauthorizedException()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Email = "test@example.com",
                Password = "WrongPassword"
            };

            _mockAuthService
                .Setup(x => x.LoginAsync(It.IsAny<LoginDto>()))
                .ThrowsAsync(new UnauthorizedAccessException("Invalid email or password"));

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedException>(
                async () => await _controller.Login(loginDto)
            );
        }
    }
}
