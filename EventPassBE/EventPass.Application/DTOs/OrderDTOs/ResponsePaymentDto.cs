namespace EventPass.Application.DTOs.OrderDTOs
{
    public class ResponsePaymentDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }
        public bool Status { get; set; }
        public DateTime TransactionDate { get; set; }
        public int OrderId { get; set; }
    }
}
