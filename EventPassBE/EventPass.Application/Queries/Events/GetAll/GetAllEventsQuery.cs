using EventPass.Application.Common.Models;
using EventPass.Application.DTOs.EventDTOs;
using MediatR;

namespace EventPass.Application.Queries.Events.GetAll
{
    public class GetEventsQuery : IRequest<PagedResult<ResponseEventDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
