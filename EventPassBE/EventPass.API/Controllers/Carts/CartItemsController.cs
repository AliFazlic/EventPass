using EventPass.Application.Commands.CartItems.Create;
using EventPass.Application.Commands.CartItems.Delete;
using EventPass.Application.Commands.Carts.Delete;
using EventPass.Application.DTOs.CartDTOs;
using EventPass.Application.Queries.CartItems.GetAll;
using EventPass.Application.Queries.CartItems.GetByCartId;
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
    public class CartItemsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponseCartItemDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await _mediator.Send(new GetAllCartItemsQuery(), ct));
        }


        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<ResponseCartItemDto>>> GetByCartId(int id, CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            try
            {
                var response = await _mediator.Send(new GetCartItemsByCartIdQuery
                {
                    cartId = id,
                    RequestingUserId = userId,
                    IsAdmin = User.IsInRole("Admin")
                }, ct);

                if (response == null)
                {
                    return NotFound();
                }

                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }


        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<ResponseCartItemDto>> Create([FromBody] CreateCartItemDto dto, CancellationToken ct)
        {
            var result = await _mediator.Send(new CreateCartItemCommand { dto = dto }, ct);
            return Ok(result);
        }


        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id, CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var response = await _mediator.Send(new DeleteCartItemCommand
            {
                Id = id,
                RequestingUserId = userId,
                IsAdmin = User.IsInRole("Admin")
            }, ct);
            if (response == false) return NotFound();
            return NoContent();
        }
    }
}
