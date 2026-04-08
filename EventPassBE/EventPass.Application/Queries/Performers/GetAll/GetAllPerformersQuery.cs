using EventPass.Application.Common.Models;
using EventPass.Application.DTOs.PerformerDTOs;
using MediatR;

namespace EventPass.Application.Queries.Performers.GetAll
{
    public class GetAllPerformersQuery : IRequest<PagedResult<PerformerDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string? Search { get; set; }
    }
}