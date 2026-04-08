using EventPass.Application.Commands.Reviews.Create;
using EventPass.Application.Commands.Reviews.Delete;
using EventPass.Application.Commands.Reviews.Update;
using EventPass.Application.DTOs.ReviewDTOs;
using EventPass.Application.Queries.Reviews.GetAll;
using EventPass.Application.Queries.Reviews.GetById;
using EventPass.Application.Queries.Reviews.GetByPerformer;
using EventPass.Application.Queries.Reviews.GetByUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EventPass.API.Controllers.Reviews
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReviewsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [EnableRateLimiting("public")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponseReviewDto>>> GetAll()
        {
            var query = new GetAllReviewsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }


        [EnableRateLimiting("public")]
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseReviewDto>> GetById(int id)
        {
            var query = new GetReviewByIdQuery { Id = id };
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [EnableRateLimiting("public")]
        [HttpGet("performer/{performerId}")]
        public async Task<ActionResult<IEnumerable<ResponseReviewDto>>> GetByPerformer(int performerId)
        {
            var query = new GetReviewsByPerformerQuery { PerformerId = performerId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<ResponseReviewDto>>> GetByUser(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!int.TryParse(userIdClaim, out var id))
            {
                return Unauthorized();
            }

            var result = await _mediator.Send(new GetReviewsByUserIdQuery { UserId = id }, cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<ResponseReviewDto>> Create([FromBody] CreateReviewDto createDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var command = new CreateReviewCommand { ReviewDto = createDto, UserId = userId };
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseReviewDto>> Update(int id, [FromBody] UpdateReviewDto updateDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var command = new UpdateReviewCommand
            {
                Id = id,
                ReviewDto = updateDto,
                UserId = userId,
                IsAdmin = User.IsInRole("Admin")
            };
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var command = new DeleteReviewCommand
            {
                Id = id,
                UserId = userId,
                IsAdmin = User.IsInRole("Admin")
            };
            var result = await _mediator.Send(command);

            if (!result)
                return NotFound();

            return NoContent();
        }

    }
}
