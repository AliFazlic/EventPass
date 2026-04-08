using EventPass.Application.Common;
using EventPass.Application.Common.Models;
using EventPass.Application.DTOs.PerformerDTOs;
using EventPass.Domain.Interfaces.Performers;
using MediatR;

namespace EventPass.Application.Queries.Performers.GetAll
{
    public class GetAllPerformersQueryHandler
        : IRequestHandler<GetAllPerformersQuery, PagedResult<PerformerDto>>
    {
        private readonly IPerformerRepository _performerRepository;

        public GetAllPerformersQueryHandler(IPerformerRepository performerRepository)
        {
            _performerRepository = performerRepository;
        }

        public async Task<PagedResult<PerformerDto>> Handle(
            GetAllPerformersQuery request,
            CancellationToken cancellationToken)
        {
            var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var (performers, totalCount) =
            await _performerRepository.GetPagedFilteredAsync(
                pageNumber,
                pageSize,
                request.Search,
                cancellationToken);

            var items = performers.Select(p => new PerformerDto
            {
                Id = p.Id,
                Name = p.Name,
                ImageURL = p.ImageURL,
                Website = p.Website,
                SocialMedia = p.SocialMedia.Select(sm => new ResponseSocialMediaDto
                {
                    Id = sm.Id,
                    Link = sm.Link
                }).ToList()
            });

            return new PagedResult<PerformerDto>(
                items,
                totalCount,
                pageNumber,
                pageSize);
        }
    }
}
