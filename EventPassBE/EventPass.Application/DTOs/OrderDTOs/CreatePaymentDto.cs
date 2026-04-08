namespace EventPass.Application.DTOs.OrderDTOs
{
    public class CreatePaymentDto
    {
        public string Method { get; set; }
        public bool Status { get; set; }
        public DateTime TransactionDate { get; set; }
        public int OrderId { get; set; }
    }
}
