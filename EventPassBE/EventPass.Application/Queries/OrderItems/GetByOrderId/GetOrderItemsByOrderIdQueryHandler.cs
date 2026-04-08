
using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Domain.Interfaces.Orders;
using MediatR;

namespace EventPass.Application.Queries.OrderItems.GetByOrderId
{
    public class GetOrderItemsByOrderIdQueryHandler: IRequestHandler<GetOrderItemsByOrderIdQuery, IEnumerable<ResponseOrderItemDto>>
    {
        private readonly IOrderItemsRepository _repository;
        private readonly IOrdersRepository _ordersRepository;

        public GetOrderItemsByOrderIdQueryHandler(IOrderItemsRepository repository, IOrdersRepository ordersRepository)
        {
            _repository = repository;
            _ordersRepository = ordersRepository;
        }

        public async Task<IEnumerable<ResponseOrderItemDto>> Handle(GetOrderItemsByOrderIdQuery query, CancellationToken ct)
        {
            var order = await _ordersRepository.GetOrderByIdAsync(query.OrderId, ct);
            if (order == null)
            {
                return null;
            }

            if (!query.IsAdmin && order.UserID != query.RequestingUserId)
            {
                throw new UnauthorizedAccessException("You do not have access to this order.");
            }

            var orderItems = await _repository.GetOrderItemsByOrderIdAsync(query.OrderId, ct);
            return orderItems.Select(oi => new ResponseOrderItemDto
            {
                Id = oi.Id,
                PriceAtPurchase = oi.PriceAtPurchase,
                OrderId = (int)oi.OrderID,
                TicketId = (int)oi.TicketID
            });
        }
    }
}
