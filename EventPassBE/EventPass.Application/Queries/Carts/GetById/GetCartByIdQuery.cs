using EventPass.Application.DTOs.CartDTOs;
using MediatR;

namespace EventPass.Application.Queries.Carts.GetById
{
    public class GetCartByIdQuery : IRequest<ResponseCartDto>
    {
        public int Id { get; set; }
        public int RequestingUserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
