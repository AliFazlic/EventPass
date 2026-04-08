using EventPass.Application.Commands.Events.Create;
using EventPass.Application.Commands.Events.Delete;
using EventPass.Application.Commands.Events.Update;
using EventPass.Application.Common.Models;
using EventPass.Application.DTOs.EventDTOs;
using EventPass.Application.Queries.Events.GetAll;
using EventPass.Application.Queries.Events.GetById;
using EventPass.Application.Queries.Events.GetByName;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using EventPass.Application.Queries.Events.FullTextSearch;
using Microsoft.Extensions.Logging;

namespace EventPass.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<EventsController> _logger;

        public EventsController(IMediator mediator, ILogger<EventsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [EnableRateLimiting("public")]
        [HttpGet]
        public async Task<ActionResult<PagedResult<ResponseEventDto>>> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = new GetEventsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        [EnableRateLimiting("authorized")]
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseEventDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var query = new GetEventByIdQuery { Id = id };
            var result = await _mediator.Send(query, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [EnableRateLimiting("authorized")]
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ResponseEventDto>>> GetByName(
            [FromQuery] string name,
            CancellationToken cancellationToken)
        {
            var query = new GetEventsByNameQuery { Name = name };
            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<ResponseEventDto>> Create([FromBody] CreateEventDto createDto, CancellationToken cancellationToken)
        {
            var command = new CreateEventCommand { EventDto = createDto };
            var result = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseEventDto>> Update(int id, [FromBody] UpdateEventDto updateDto, CancellationToken cancellationToken)
        {
            var command = new UpdateEventCommand { Id = id, EventDto = updateDto };
            var result = await _mediator.Send(command, cancellationToken);

            if (result == null)
                return NotFound();

            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var command = new DeleteEventCommand { Id = id };
            var result = await _mediator.Send(command, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("fulltext-search")]
        public async Task<ActionResult<IEnumerable<EventSearchResultDto>>> FullTextSearch(
        [FromQuery] string query,
        CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogDebug("FullTextSearch requested. Query length: {QueryLength}", query?.Length ?? 0);

                if (string.IsNullOrWhiteSpace(query))
                {
                    return BadRequest(new { error = "Search query cannot be empty" });
                }

                var searchQuery = new FullTextSearchEventsQuery { SearchTerm = query };
                var result = await _mediator.Send(searchQuery, cancellationToken);
                _logger.LogInformation("FullTextSearch completed with {Count} results.", result.Count());
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while executing full-text search.");
                return StatusCode(500, new { message = "An error occurred while searching." });
            }
        }
    }
}
