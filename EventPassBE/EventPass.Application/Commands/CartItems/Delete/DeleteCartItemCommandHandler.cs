using EventPass.Domain.Interfaces.Carts;
using MediatR;

namespace EventPass.Application.Commands.CartItems.Delete
{
    public class DeleteCartItemCommandHandler: IRequestHandler<DeleteCartItemCommand, bool>
    {
        ICartItemsRepository _repository;

        public DeleteCartItemCommandHandler(ICartItemsRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteCartItemCommand command, CancellationToken cancellationToken)
        {
            var cartItem = await _repository.GetCartItemByIdAsync(command.Id, cancellationToken);
            if (cartItem == null)
            {
                return false;
            }

            var ownerId = cartItem.Cart?.UserID;
            if (!command.IsAdmin && ownerId != command.RequestingUserId)
            {
                return false;
            }

            return await _repository.DeleteCartItemAsync(command.Id, cancellationToken);
        }
    }
}
