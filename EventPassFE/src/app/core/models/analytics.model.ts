export interface TopEvent {
  eventName: string;
  ticketsSold: number;
  revenue: number;
}

export interface AnalyticsData {
  totalUsers: number;
  totalTicketsSold: number;
  totalRevenue: number;
  totalOrders: number;
  topEvents: TopEvent[];
}
