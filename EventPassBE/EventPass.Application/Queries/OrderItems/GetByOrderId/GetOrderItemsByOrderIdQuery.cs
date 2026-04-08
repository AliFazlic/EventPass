using EventPass.Application.DTOs.OrderDTOs;
using MediatR;

namespace EventPass.Application.Queries.OrderItems.GetByOrderId
{
    public class GetOrderItemsByOrderIdQuery: IRequest<IEnumerable<ResponseOrderItemDto>>
    {
        public int OrderId { get; set; }
        public int RequestingUserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
