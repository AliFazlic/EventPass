using EventPass.Application.DTOs.EventDTOs;
using EventPass.Domain.Interfaces;
using MediatR;

namespace EventPass.Application.Queries.Events.FullTextSearch
{
    public class FullTextSearchEventsHandler : IRequestHandler<FullTextSearchEventsQuery, IEnumerable<EventSearchResultDto>>
    {
        private readonly IEventRepository _repository;

        public FullTextSearchEventsHandler(IEventRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<EventSearchResultDto>> Handle(FullTextSearchEventsQuery request, CancellationToken cancellationToken)
        {
            var events = await _repository.FullTextSearchAsync(request.SearchTerm, cancellationToken);

            return events.Select(e => new EventSearchResultDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                BannerURL = e.BannerURL,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                PerformerName = e.Performer?.Name ?? string.Empty,
                CategoryName = e.Category?.Name ?? string.Empty,
                OrganizerName = e.Organizer?.Name ?? string.Empty,
                Rank = 0
            });
        }
    }
}