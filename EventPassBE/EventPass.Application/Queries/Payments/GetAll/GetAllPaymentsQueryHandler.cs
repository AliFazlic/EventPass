using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Domain.Interfaces.Orders;
using MediatR;

namespace EventPass.Application.Queries.Payments.GetAll
{
    public class GetAllPaymentsQueryHandler: IRequestHandler<GetAllPaymentsQuery, IEnumerable<ResponsePaymentDto>>
    {
        IPaymentsRepository _repository;

        public GetAllPaymentsQueryHandler(IPaymentsRepository repository)
        {
            _repository = repository;
        }   

        public async Task<IEnumerable<ResponsePaymentDto>> Handle(GetAllPaymentsQuery query, CancellationToken cancellationToken)
        {
            var payments = await _repository.GetAllPaymentsAsync(cancellationToken);
            return payments.Select(payment => new ResponsePaymentDto
            {
                Id = payment.Id,
                Amount = payment.Order.TotalAmount,
                Method = payment.Method,
                Status = payment.Status,
                TransactionDate = payment.TransactionDate,
                OrderId = (int)payment.OrderID
            });
        }
    }
}
