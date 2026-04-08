using MediatR;

namespace EventPass.Application.Commands.Orders.Delete
{
    public class DeleteOrderCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public int RequestingUserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
