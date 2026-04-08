using EventPass.Application.DTOs.ReviewDTOs;
using MediatR;

namespace EventPass.Application.Commands.Reviews.Create
{
    public class CreateReviewCommand : IRequest<ResponseReviewDto>
    {
        public required CreateReviewDto ReviewDto { get; set; }
        public int UserId { get; set; }
    }
}
