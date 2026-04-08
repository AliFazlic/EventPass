using MediatR;

namespace EventPass.Application.Commands.Tokens.Revoke
{
    public class RevokeRefreshTokensCommand : IRequest
    {
        public int UserId { get; set; }
    }
}
