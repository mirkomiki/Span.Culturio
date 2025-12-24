using Microsoft.AspNetCore.Mvc;

namespace Span.Culturio.Api.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login()
        {
            return Ok(new { token = "dummy-token" });
        }

        [HttpPost("register")]
        public IActionResult Register()
        {
            return Ok();
        }
    }
}
