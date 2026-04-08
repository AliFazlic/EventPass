using EventPass.Application.Queries.Analytics;
using EventPass.API.Hubs;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace EventPass.API.BackgroundServices
{
    public class AnalyticsBroadcastService : BackgroundService
    {
        private readonly IHubContext<AnalyticsHub> _hubContext;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<AnalyticsBroadcastService> _logger;

        public AnalyticsBroadcastService(
            IHubContext<AnalyticsHub> hubContext,
            IServiceScopeFactory scopeFactory,
            ILogger<AnalyticsBroadcastService> logger)
        {
            _hubContext = hubContext;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await BroadcastAnalytics(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task BroadcastAnalytics(CancellationToken ct)
        {
            if (!AnalyticsHub.HasConnectedClients)
            {
                _logger.LogDebug("Skipping analytics broadcast because there are no connected admin clients.");
                return;
            }

            using var scope = _scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var analytics = await mediator.Send(new GetAnalyticsQuery(), ct);
            await _hubContext.Clients.All.SendAsync("ReceiveAnalytics", analytics, ct);
        }
    }
}
