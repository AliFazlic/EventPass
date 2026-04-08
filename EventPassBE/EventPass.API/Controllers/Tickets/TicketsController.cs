using EventPass.Application.Commands.Tickets.Create;
using EventPass.Application.Commands.Tickets.Delete;
using EventPass.Application.DTOs.TicketDTOs;
using EventPass.Application.Queries.Tickets.GetAll;
using EventPass.Application.Queries.Tickets.GetByEvent;
using EventPass.Application.Queries.Tickets.GetTicketPdf;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EventPass.API.Controllers.Tickets
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        IMediator _mediator;
        public TicketsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpPost]

        public async Task<ActionResult<ResponseTicketDTO>> put([FromBody] CreateTicketDto ticket, CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var result = await _mediator.Send(new CreateTicketCommand
            {
                UserId = userId,
                TicketTypeId = ticket.TicketTypeId
            }, ct);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpDelete("{id}")]

        public async Task<ActionResult<bool>> delete(int id,CancellationToken ct)
        {
          
            var result = await _mediator.Send(new DeleteTicketCommand {TicketId = id },ct);
            if (result == false)
            {
                return NotFound();
            }
            else return NoContent();
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet]

        public async Task<ActionResult<IEnumerable<ResponseTicketDTO>>> get(CancellationToken ct) {
        var result = await _mediator.Send(new GetAllTicketsQuery(), ct);
        return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("event/{eventId}")]
        public async Task<ActionResult<IEnumerable<ResponseTicketDTO>>> getByEvent(int eventId,CancellationToken ct)
        {
            var result =await _mediator.Send(new GetTicketsByEventQuery { EventId = eventId }, ct);
            return Ok(result);
        }

        [Authorize]
        [EnableRateLimiting("authorized")]
        [HttpGet("pdf/{ticketId}")]
        public async Task<IActionResult> getPdf(int ticketId, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetTicketPdfQuery(ticketId), ct);
            return File(result, "application/pdf", $"Ticket_{ticketId}.pdf");
        }


    }
}
