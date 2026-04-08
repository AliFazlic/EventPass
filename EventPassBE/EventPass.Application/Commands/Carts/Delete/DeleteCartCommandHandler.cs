using EventPass.Domain.Interfaces.Carts;
using MediatR;

namespace EventPass.Application.Commands.Carts.Delete
{
    public class DeleteCartCommandHandler: IRequestHandler<DeleteCartCommand, bool>
    {
        ICartsRepository _repository;

        public DeleteCartCommandHandler(ICartsRepository repository)
        {
            _repository = repository;
        }
        public async Task<bool> Handle(DeleteCartCommand command, CancellationToken cancellationToken)
        {
            var cart = await _repository.GetCartByIdAsync(command.Id, cancellationToken);
            if (cart == null)
            {
                return false;
            }

            if (!command.IsAdmin && cart.UserID != command.RequestingUserId)
            {
                return false;
            }

            return await _repository.DeleteCartAsync(command.Id, cancellationToken);
        }
    }
}
