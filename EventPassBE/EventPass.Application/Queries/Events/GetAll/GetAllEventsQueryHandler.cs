using EventPass.Application.Common.Models;
using EventPass.Application.DTOs.EventDTOs;
using EventPass.Domain.Interfaces;
using MediatR;

namespace EventPass.Application.Queries.Events.GetAll
{
    public class GetEventsQueryHandler : IRequestHandler<GetEventsQuery, PagedResult<ResponseEventDto>>
    {
        private readonly IEventRepository _eventRepository;

        public GetEventsQueryHandler(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<PagedResult<ResponseEventDto>> Handle(GetEventsQuery request, CancellationToken cancellationToken)
        {

            var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (events, totalCount) = await _eventRepository
                .GetPagedAsync(pageNumber, pageSize, cancellationToken);

            var items = events.Select(e => new ResponseEventDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                BannerURL = e.BannerURL,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                Duration = e.Duration,
                MinimumAge = e.MinimumAge,
                PerformerID = (int)e.PerformerID,
                PerformerName = e.Performer?.Name,
                CategoryId = (int)e.CategoryId,
                CategoryName = e.Category?.Name,
                OrganizerID = (int)e.OrganizerID,
                OrganizerName = e.Organizer?.Name,
                VenueId = (int)e.VenueId,
                VenueName = e.Venue?.Name 
            });

            return new PagedResult<ResponseEventDto>(items, totalCount, pageNumber, pageSize);
        }
    }
}
