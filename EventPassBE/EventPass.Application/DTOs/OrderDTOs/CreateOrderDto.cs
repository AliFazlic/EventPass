namespace EventPass.Application.DTOs.OrderDTOs
{
    public class CreateOrderDto
    {
        public DateTime OrderDate { get; set; }
        public bool PaymentStatus { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public int TransactionNumber { get; set; }
        public List<CreateOrderLineItemDto> Items { get; set; } = new();
    }

    public class CreateOrderLineItemDto
    {
        public int EventId { get; set; }
        public int TicketTypeId { get; set; }
        public int Quantity { get; set; }
    }
}
