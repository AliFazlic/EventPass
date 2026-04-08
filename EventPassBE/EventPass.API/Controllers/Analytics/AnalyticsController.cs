using EventPass.Application.DTOs.AnalyticsDTOs;
using EventPass.Application.Queries.Analytics;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventPass.API.Controllers.Analytics
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AnalyticsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<AnalyticsDto>> Get(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAnalyticsQuery(), ct);
            return Ok(result);
        }
    }
}
