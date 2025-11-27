using Microsoft.AspNetCore.Mvc;

namespace ManageTask.API.Controllers
{
    [Route("api/[controller]")]
    public class HelloController : BaseApiController
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hello World", "Welcome to ManageTask API");
        }
    }
}
