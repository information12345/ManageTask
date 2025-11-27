using Microsoft.AspNetCore.Mvc;
using ManageTask.API.Models;
using ManageTask.API.Exceptions;

namespace ManageTask.API.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult Ok<T>(T data, string message = "Success")
        {
            var response = ApiResponse<T>.SuccessResponse(data, message);
            return base.Ok(response);
        }

        protected IActionResult Created<T>(T data, string message = "Resource created successfully")
        {
            var response = ApiResponse<T>.SuccessResponse(data, message);
            return base.StatusCode(201, response);
        }

        protected IActionResult NoContent(string message = "Operation completed successfully")
        {
            var response = ApiResponse<object?>.SuccessResponse(null, message);
            return base.Ok(response);
        }

        protected void ValidateModelState()
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                    );

                throw new Exceptions.ValidationException(errors);
            }
        }

        protected int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                           ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new UnauthorizedException("User ID not found in token");
            }

            return int.Parse(userIdClaim);
        }

        protected bool IsAdmin()
        {
            return User.IsInRole("ADMIN");
        }
    }
}
