using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading;

namespace EventPass.API.Hubs
{
    [Authorize(Roles = "Admin")]
    public class AnalyticsHub : Hub
    {
        private static int _connectedClients;

        public static bool HasConnectedClients => Volatile.Read(ref _connectedClients) > 0;

        public override Task OnConnectedAsync()
        {
            Interlocked.Increment(ref _connectedClients);
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            Interlocked.Decrement(ref _connectedClients);
            return base.OnDisconnectedAsync(exception);
        }
    }
}
