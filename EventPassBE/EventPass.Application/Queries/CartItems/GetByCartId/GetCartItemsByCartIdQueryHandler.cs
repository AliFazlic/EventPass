using EventPass.Application.DTOs.CartDTOs;
using EventPass.Domain.Interfaces.Carts;
using MediatR;

namespace EventPass.Application.Queries.CartItems.GetByCartId
{
    public class GetCartItemsByCartIdHandler : IRequestHandler<GetCartItemsByCartIdQuery, IEnumerable<ResponseCartItemDto>>
    {
        private readonly ICartItemsRepository _repository;
        private readonly ICartsRepository _cartsRepository;

        public GetCartItemsByCartIdHandler(ICartItemsRepository repository, ICartsRepository cartsRepository)
        {
            _repository = repository;
            _cartsRepository = cartsRepository;
        }

        public async Task<IEnumerable<ResponseCartItemDto>> Handle(GetCartItemsByCartIdQuery query, CancellationToken cancellationToken)
        {
            var cart = await _cartsRepository.GetCartByIdAsync(query.cartId, cancellationToken);
            if (cart == null)
            {
                return null;
            }

            if (!query.IsAdmin && cart.UserID != query.RequestingUserId)
            {
                throw new UnauthorizedAccessException("You do not have access to this cart.");
            }

            var items = await _repository.GetCartItemsByCartIdAsync(query.cartId, cancellationToken);
            if (items == null)
            {
                return null;
            }

            return items.Select(i => new ResponseCartItemDto
            {
                Id = i.Id,
                cartId = (int)i.CartId,
                ticketId = (int)i.TicketID
            });
        }
    }
}
