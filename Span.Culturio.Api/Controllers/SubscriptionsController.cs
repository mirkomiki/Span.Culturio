using Microsoft.AspNetCore.Mvc;
using Span.Culturio.Api.Dtos;
using Span.Culturio.Api.Services;

namespace Span.Culturio.Api.Controllers
{
    [ApiController]
    [Route("subscriptions")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly SubscriptionsService _service;

        public SubscriptionsController(SubscriptionsService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSubscriptionDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? userId)
        {
            return Ok(await _service.GetSubscriptionsAsync(userId));
        }

        [HttpPost("track-visit")]
        public async Task<IActionResult> TrackVisit(TrackVisitDto dto)
        {
            await _service.TrackVisitAsync(dto);
            return Ok();
        }

        [HttpPost("activate")]
        public async Task<IActionResult> Activate(ActivateSubscriptionDto dto)
        {
            await _service.ActivateAsync(dto);
            return Ok();
        }
    }
}
