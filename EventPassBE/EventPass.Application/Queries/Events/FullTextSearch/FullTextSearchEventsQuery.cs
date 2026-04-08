using EventPass.Application.DTOs.EventDTOs;
using MediatR;

namespace EventPass.Application.Queries.Events.FullTextSearch
{
    public class FullTextSearchEventsQuery : IRequest<IEnumerable<EventSearchResultDto>>
    {
        public string SearchTerm { get; set; }
    }
}