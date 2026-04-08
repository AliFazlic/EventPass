

using EventPass.Domain.Interfaces.Orders;
using MediatR;

namespace EventPass.Application.Commands.OrderItems.Delete
{
    public class DeleteOrderItemCommandHandler: IRequestHandler<DeleteOrderItemCommand, bool>
    {
        IOrderItemsRepository _repository;

        public DeleteOrderItemCommandHandler(IOrderItemsRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteOrderItemCommand command, CancellationToken ct)
        {
            var orderItem = await _repository.GetOrderItemByIdAsync(command.Id, ct);
            if (orderItem == null)
            {
                return false;
            }

            var ownerId = orderItem.Order?.UserID;
            if (!command.IsAdmin && ownerId != command.RequestingUserId)
            {
                return false;
            }

            return await _repository.DeleteOrderItemAsync(command.Id, ct);
        }
    }
}
