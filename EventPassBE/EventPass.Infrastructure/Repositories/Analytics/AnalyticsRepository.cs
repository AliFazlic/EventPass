using EventPass.Domain.Interfaces.Analytics;
using EventPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPass.Infrastructure.Repositories.Analytics
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly EventPassDbContext _context;

        public AnalyticsRepository(EventPassDbContext context)
        {
            _context = context;
        }

        public async Task<AnalyticsData> GetAnalyticsAsync(CancellationToken ct)
        {
            var totalUsers = await _context.Users.CountAsync(ct);
            var totalTicketsSold = await _context.OrderItems.CountAsync(ct);
            var totalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount, ct);
            var totalOrders = await _context.Orders.CountAsync(ct);

            var topEvents = await _context.Database
                .SqlQueryRaw<TopEventData>(@"
                    SELECT 
                        e.Name AS EventName,
                        COUNT(oi.Id) AS TicketsSold,
                        SUM(oi.PriceAtPurchase) AS Revenue
                    FROM OrderItems oi
                    JOIN Tickets t ON oi.TicketID = t.Id
                    JOIN TicketTypes tt ON t.TicketTypeID = tt.Id
                    JOIN Events e ON tt.EventID = e.Id
                    GROUP BY e.Name
                    ORDER BY TicketsSold DESC
                ")
                .ToListAsync(ct);

            return new AnalyticsData
            {
                TotalUsers = totalUsers,
                TotalTicketsSold = totalTicketsSold,
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                TopEvents = topEvents.Take(3).Select(e => new TopEventData
                {
                    EventName = e.EventName,
                    TicketsSold = e.TicketsSold,
                    Revenue = e.Revenue
                }).ToList()
            };
        }
    }
}