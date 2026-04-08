using EventPass.Application.Commands.OrderItems.Create;
using EventPass.Application.Commands.OrderItems.Delete;
using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Application.Queries.OrderItems.GetAll;
using EventPass.Application.Queries.OrderItems.GetByOrderId;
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
    public class OrderItemsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrderItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponseOrderItemDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllOrderItemsQuery(), cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<ResponseOrderDto>>> GetByOrderId(int id, CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            try
            {
                var result = await _mediator.Send(new GetOrderItemsByOrderIdQuery
                {
                    OrderId = id,
                    RequestingUserId = userId,
                    IsAdmin = User.IsInRole("Admin")
                }, cancellationToken);

                if (result == null)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }


        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<ResponseOrderDto>> Create([FromBody] CreateOrderItemDto item, CancellationToken ct)
        {
            var result = await _mediator.Send(new CreateOrderItemCommand { Dto = item }, ct);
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

            var result = await _mediator.Send(new DeleteOrderItemCommand
            {
                Id = id,
                RequestingUserId = userId,
                IsAdmin = User.IsInRole("Admin")
            }, ct);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

}
