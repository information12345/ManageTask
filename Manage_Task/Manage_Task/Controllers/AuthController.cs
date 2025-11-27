using Microsoft.AspNetCore.Mvc;
using ManageTask.Application.Interfaces;
using ManageTask.Application.DTOs;
using ManageTask.API.Exceptions;

namespace ManageTask.API.Controllers
{
    [Route("api/[controller]")]
    public class AuthController : BaseApiController
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            ValidateModelState();

            try
            {
                var response = await _authService.RegisterAsync(registerDto);
                return Created(response, "User registered successfully");
            }
            catch (InvalidOperationException ex)
            {
                throw new BadRequestException(ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            ValidateModelState();

            try
            {
                var response = await _authService.LoginAsync(loginDto);
                return Ok(response, "Login successful");
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedException(ex.Message);
            }
        }
    }
}
