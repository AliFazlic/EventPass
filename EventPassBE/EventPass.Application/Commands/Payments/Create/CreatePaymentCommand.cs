using EventPass.Application.DTOs.OrderDTOs;
using MediatR;

namespace EventPass.Application.Commands.Payments.Create
{
    public class CreatePaymentCommand: IRequest<ResponsePaymentDto>
    {
        public CreatePaymentDto Dto { get; set; }
        public int RequestingUserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
