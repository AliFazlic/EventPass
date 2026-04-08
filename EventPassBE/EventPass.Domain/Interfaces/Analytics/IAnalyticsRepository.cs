namespace EventPass.Domain.Interfaces.Analytics
{
    public class AnalyticsData
    {
        public int TotalUsers { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public IEnumerable<TopEventData> TopEvents { get; set; } = new List<TopEventData>();
    }

    public class TopEventData
    {
        public string EventName { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public interface IAnalyticsRepository
    {
        Task<AnalyticsData> GetAnalyticsAsync(CancellationToken ct);
    }
}