using MediatR;

namespace EventPass.Application.Commands.Reviews.Delete
{
    public class DeleteReviewCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
