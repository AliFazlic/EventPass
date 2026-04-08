using EventPass.Domain.Interfaces.Tokens;
using Microsoft.Extensions.Logging;

namespace EventPass.API.BackgroundServices
{
    public class RefreshTokenCleanupService : BackgroundService
    {
        private static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(6);
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RefreshTokenCleanupService> _logger;

        public RefreshTokenCleanupService(
            IServiceScopeFactory scopeFactory,
            ILogger<RefreshTokenCleanupService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var refreshTokenRepository = scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
                    var removedCount = await refreshTokenRepository.RemoveExpiredAsync(DateTime.UtcNow, stoppingToken);

                    if (removedCount > 0)
                    {
                        _logger.LogInformation("Removed {RemovedCount} expired refresh tokens.", removedCount);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed while cleaning expired refresh tokens.");
                }

                await Task.Delay(CleanupInterval, stoppingToken);
            }
        }
    }
}
