using EventPass.Application.DTOs.AnalyticsDTOs;
using EventPass.Domain.Interfaces.Analytics;
using MediatR;

namespace EventPass.Application.Queries.Analytics
{
    public class GetAnalyticsQueryHandler : IRequestHandler<GetAnalyticsQuery, AnalyticsDto>
    {
        private readonly IAnalyticsRepository _repository;

        public GetAnalyticsQueryHandler(IAnalyticsRepository repository)
        {
            _repository = repository;
        }

        public async Task<AnalyticsDto> Handle(GetAnalyticsQuery request, CancellationToken ct)
        {
            var data = await _repository.GetAnalyticsAsync(ct);

            return new AnalyticsDto
            {
                TotalUsers = data.TotalUsers,
                TotalTicketsSold = data.TotalTicketsSold,
                TotalRevenue = data.TotalRevenue,
                TotalOrders = data.TotalOrders,
                TopEvents = data.TopEvents.Select(e => new TopEventDto
                {
                    EventName = e.EventName,
                    TicketsSold = e.TicketsSold,
                    Revenue = e.Revenue
                })
            };
        }
    }
}