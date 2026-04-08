using EventPass.Application.Commands.Orders.Create;
using EventPass.Application.Commands.Orders.Delete;
using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Application.Queries.Orders.GetAll;
using EventPass.Application.Queries.Orders.GetById;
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
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponseOrderDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllOrdersQuery(), cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseOrderDto>> GetById(int id, CancellationToken ct)
        {
            if (!TryGetRequestingUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = await _mediator.Send(new GetOrderByIdQuery
            {
                Id = id,
                RequestingUserId = userId,
                IsAdmin = User.IsInRole("Admin")
            }, ct);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<ResponseOrderDto>> Create([FromBody] CreateOrderDto newOrder, CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var response = await _mediator.Send(new CreateOrderCommand
            {
                Dto = newOrder,
                UserId = userId
            }, ct);
            return Ok(response);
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

            var result = await _mediator.Send(new DeleteOrderCommand
            {
                Id = id,
                RequestingUserId = userId,
                IsAdmin = User.IsInRole("Admin")
            }, ct);
            if (!result) return NotFound();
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
