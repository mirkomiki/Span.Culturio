using Microsoft.AspNetCore.Mvc;
using Span.Culturio.Api.Services;

namespace Span.Culturio.Api.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly UsersService _service;

        public UsersController(UsersService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int pageSize, int pageIndex)
        {
            var (data, total) = await _service.GetUsersAsync(pageIndex, pageSize);

            return Ok(new { data, totalCount = total });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var u = await _service.GetUserAsync(id);
            if (u == null) return NotFound();
            return Ok(u);
        }
    }
}
