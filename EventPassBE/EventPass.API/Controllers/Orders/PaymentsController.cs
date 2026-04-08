using EventPass.Application.Commands.Payments.Create;
using EventPass.Application.Commands.Payments.Delete;
using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Application.Queries.Payments.GetAll;
using EventPass.Application.Queries.Payments.GetByUserId;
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
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("authorized")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponsePaymentDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllPaymentsQuery(), cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<ResponsePaymentDto>>> GetByUserId(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var id)) return NotFound(new {Message = "Ne valja"});
            else return Ok(await _mediator.Send(new GetPaymentsByUserIdQuery { userId = id }, cancellationToken));
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPost]
        public async Task<ActionResult<ResponsePaymentDto>> Create([FromBody] CreatePaymentDto newPayment, CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            try
            {
                var response = await _mediator.Send(new CreatePaymentCommand
                {
                    Dto = newPayment,
                    RequestingUserId = userId,
                    IsAdmin = User.IsInRole("Admin")
                }, ct);

                if (response == null)
                {
                    return NotFound(new { Message = "Order not found." });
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
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id, CancellationToken cancellation)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var deleted = await _mediator.Send(new DeletePaymentCommand
            {
                Id = id,
                RequestingUserId = userId,
                IsAdmin = User.IsInRole("Admin")
            }, cancellation);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

}
