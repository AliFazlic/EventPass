using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventPass.Application.DTOs.AnalyticsDTOs
{
    public class AnalyticsDto
    {
        public int TotalUsers { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public IEnumerable<TopEventDto> TopEvents { get; set; } = new List<TopEventDto>();
    }

    public class TopEventDto
    {
        public string EventName { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
    }
}