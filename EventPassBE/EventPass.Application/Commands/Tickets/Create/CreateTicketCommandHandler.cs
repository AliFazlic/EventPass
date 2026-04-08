using EventPass.Application.DTOs.TicketDTOs;
using EventPass.Domain.Entities.Tickets;
using EventPass.Domain.Interfaces.Tickets;
using MediatR;
using System.Security.Cryptography;

namespace EventPass.Application.Commands.Tickets.Create
{
    public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, ResponseTicketDTO>
    {
        private const int MinTicketNumber = 100000000;
        private const int MaxTicketNumberExclusive = 1000000000;
        private const int MaxGenerationAttempts = 10;
        private readonly ITicketRepository _repository;

        public CreateTicketCommandHandler(ITicketRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseTicketDTO> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            var newTicket = new Ticket
            {
                UserID = request.UserId,
                TicketTypeID = request.TicketTypeId,
                TicketNumber = await GenerateUniqueTicketNumberAsync(cancellationToken)
            };

            var addedTicket = await _repository.AddTicketAsync(newTicket, cancellationToken);

            return new ResponseTicketDTO
            {
                Id = addedTicket.Id,
                ticketNumber = addedTicket.TicketNumber,
                UserId = (int)addedTicket.UserID,
                ticketTypeId = (int)addedTicket.TicketTypeID
            };
        }

        private async Task<int> GenerateUniqueTicketNumberAsync(CancellationToken cancellationToken)
        {
            for (var attempt = 0; attempt < MaxGenerationAttempts; attempt++)
            {
                var candidate = RandomNumberGenerator.GetInt32(MinTicketNumber, MaxTicketNumberExclusive);
                var alreadyExists = await _repository.TicketNumberExistsAsync(candidate, cancellationToken);
                if (!alreadyExists)
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException("Failed to generate a unique ticket number. Please try again.");
        }
    }
}
