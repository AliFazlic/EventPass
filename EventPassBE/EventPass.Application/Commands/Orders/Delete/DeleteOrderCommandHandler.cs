using EventPass.Domain.Interfaces.Orders;
using MediatR;

namespace EventPass.Application.Commands.Orders.Delete
{
    public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, bool>
    {
        private readonly IOrdersRepository _repository;

        public DeleteOrderCommandHandler(IOrdersRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteOrderCommand command, CancellationToken cancellationToken)
        {
            var order = await _repository.GetOrderByIdAsync(command.Id, cancellationToken);
            if (order == null)
            {
                return false;
            }

            if (!command.IsAdmin && order.UserID != command.RequestingUserId)
            {
                return false;
            }

            return await _repository.DeleteOrderAsync(command.Id, cancellationToken);
        }
    }
}
