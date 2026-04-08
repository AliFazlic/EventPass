using EventPass.Application.Commands.Carts.Create;
using EventPass.Application.Commands.Carts.Delete;
using EventPass.Application.DTOs.CartDTOs;
using EventPass.Application.Queries.Carts.GetAll;
using EventPass.Application.Queries.Carts.GetById;
using EventPass.Application.Queries.Carts.GetByUserId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EventPass.API.Controllers.Orders
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpGet]
        public async Task<IEnumerable<ResponseCartDto>> GetAll(CancellationToken ct)
        {
            return await _mediator.Send(new GetAllCartsQuery(), ct);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseCartDto>> GetById(int id, CancellationToken ct)
        {
            if (!TryGetRequestingUserId(out var userId))
            {
                return Unauthorized();
            }

            var response = await _mediator.Send(new GetCartByIdQuery
            {
                Id = id,
                RequestingUserId = userId,
                IsAdmin = User.IsInRole("Admin")
            }, ct);

            if (response == null) return NotFound();
            return Ok(response);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("me")]
        public async Task<ActionResult<ResponseCartDto>> GetByUserId(CancellationToken ct)
        {
            if (!TryGetRequestingUserId(out var id))
            {
                return Unauthorized();
            }

            var response = await _mediator.Send(new GetCartByUserIdQuery { userId = id }, ct);
            if (response == null) return NotFound();
            return Ok(response);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<ResponseCartDto>> Create(CancellationToken ct)
        {
            if (!TryGetRequestingUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await _mediator.Send(new CreateCartCommand { UserId = userId }, ct);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id, CancellationToken ct)
        {
            if (!TryGetRequestingUserId(out var userId))
            {
                return Unauthorized();
            }

            var response = await _mediator.Send(new DeleteCartCommand
            {
                Id = id,
                RequestingUserId = userId,
                IsAdmin = User.IsInRole("Admin")
            }, ct);
            if (response == false) return NotFound();
            return NoContent();
        }

        private bool TryGetRequestingUserId(out int userId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            return int.TryParse(userIdClaim, out userId);
        }
    }
}
