using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Domain.Entities.Payments;
using EventPass.Domain.Interfaces.Orders;
using MediatR;

namespace EventPass.Application.Commands.Payments.Create
{
    public class CreatePaymentCommandHandler: IRequestHandler<CreatePaymentCommand, ResponsePaymentDto>
    {
        private readonly IPaymentsRepository _repository;
        private readonly IOrdersRepository _ordersRepository;
        
        public CreatePaymentCommandHandler(IPaymentsRepository repository, IOrdersRepository ordersRepository)
        {
            _repository = repository;
            _ordersRepository = ordersRepository;
        }

        public async Task<ResponsePaymentDto> Handle(CreatePaymentCommand command, CancellationToken cancellationToken)
        {
            var order = await _ordersRepository.GetOrderByIdAsync(command.Dto.OrderId, cancellationToken);
            if (order == null)
            {
                return null;
            }

            if (!command.IsAdmin && order.UserID != command.RequestingUserId)
            {
                throw new UnauthorizedAccessException("You do not have access to create a payment for this order.");
            }

            var newPayment = new Payment
            {
                Amount = order.TotalAmount,
                Method = command.Dto.Method,
                Status = command.Dto.Status,
                TransactionDate = command.Dto.TransactionDate == default
                    ? DateTime.UtcNow
                    : command.Dto.TransactionDate.ToUniversalTime(),
                OrderID = order.Id
            };
            var response = await _repository.AddPaymentAsync(newPayment, cancellationToken);
            return new ResponsePaymentDto
            {
                Id = response.Id,
                Amount = response.Amount,
                Method = response.Method,
                Status = response.Status,
                TransactionDate = response.TransactionDate,
                OrderId = (int)response.OrderID
            };
        }
    }
}
