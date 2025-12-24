using Microsoft.AspNetCore.Mvc;
using Span.Culturio.Api.Dtos;
using Span.Culturio.Api.Services;

namespace Span.Culturio.Api.Controllers
{
    [ApiController]
    [Route("culture-objects")]
    public class CultureObjectsController : ControllerBase
    {
        private readonly CultureObjectsService _service;

        public CultureObjectsController(CultureObjectsService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCultureObjectDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var obj = await _service.GetByIdAsync(id);
            if (obj == null) return NotFound();
            return Ok(obj);
        }
    }
}
