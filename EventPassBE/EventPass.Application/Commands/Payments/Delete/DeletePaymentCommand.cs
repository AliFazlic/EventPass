using MediatR;

namespace EventPass.Application.Commands.Payments.Delete
{
    public class DeletePaymentCommand: IRequest<bool>
    {
        public int Id { get; set; }
        public int RequestingUserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
