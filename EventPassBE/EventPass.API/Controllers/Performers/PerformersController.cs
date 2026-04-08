using EventPass.Application.Commands.Performers;
using EventPass.Application.Common.Models;
using EventPass.Application.DTOs.PerformerDTOs;
using EventPass.Application.Queries.Performers.GetAll;
using EventPass.Application.Queries.Performers.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EventPass.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PerformersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [EnableRateLimiting("public")]
        [HttpGet]
        public async Task<ActionResult<PagedResult<PerformerDto>>> GetAll(
          [FromQuery] int pageNumber = 1,
          [FromQuery] int pageSize = 10,
          [FromQuery] string? search = null,
          CancellationToken cancellationToken = default)
        {
            var query = new GetAllPerformersQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search
            };

            var result = await _mediator.Send(query, cancellationToken);
            return Ok(result);
        }

        [EnableRateLimiting("public")]
        [HttpGet("{id}")]
        public async Task<ActionResult<PerformerDto>> GetById(int id)
        {
            var query = new GetPerformerByIdQuery { Id = id };
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<PerformerDto>> Create([FromBody] CreatePerformerDto createDto)
        {
            var command = new CreatePerformerCommand { PerformerDto = createDto };
            var result = await _mediator.Send(command);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpPut("{id}")]
        public async Task<ActionResult<PerformerDto>> Update(int id, [FromBody] UpdatePerformerDto updateDto)
        {
            var command = new UpdatePerformerCommand
            {
                Id = id,
                PerformerDto = updateDto
            };

            var result = await _mediator.Send(command);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeletePerformerCommand { Id = id };
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
