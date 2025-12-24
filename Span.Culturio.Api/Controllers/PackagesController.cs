using Microsoft.AspNetCore.Mvc;
using Span.Culturio.Api.Services;

namespace Span.Culturio.Api.Controllers
{
    [ApiController]
    [Route("packages")]
    public class PackagesController : ControllerBase
    {
        private readonly PackagesService _service;

        public PackagesController(PackagesService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetPackagesAsync());
        }
    }
}
