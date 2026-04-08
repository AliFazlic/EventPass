using EventPass.Application.DTOs.AnalyticsDTOs;
using MediatR;

namespace EventPass.Application.Queries.Analytics
{
    public class GetAnalyticsQuery : IRequest<AnalyticsDto>
    {
    }
}