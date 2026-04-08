namespace EventPass.Application.DTOs.OrderDTOs
{
    public class ResponseOrderItemDto
    {
        public int Id { get; set; }
        public decimal PriceAtPurchase { get; set; }
        public int OrderId { get; set; }
        public int TicketId { get; set; }
    }
}
