using EventPass.Application.DTOs.CartDTOs;
using EventPass.Domain.Interfaces.Carts;
using MediatR;

namespace EventPass.Application.Queries.Carts.GetById
{
    public class GetCartByIdQueryHandler : IRequestHandler<GetCartByIdQuery, ResponseCartDto>
    {
        private readonly ICartsRepository _repository;

        public GetCartByIdQueryHandler(ICartsRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseCartDto> Handle(GetCartByIdQuery query, CancellationToken cancellationToken)
        {
            var cart = await _repository.GetCartByIdAsync(query.Id, cancellationToken);
            if (cart == null)
            {
                return null;
            }

            if (!query.IsAdmin && cart.UserID != query.RequestingUserId)
            {
                return null;
            }

            return new ResponseCartDto
            {
                Id = cart.Id,
                userId = (int)cart.UserID
            };
        }
    }
}
