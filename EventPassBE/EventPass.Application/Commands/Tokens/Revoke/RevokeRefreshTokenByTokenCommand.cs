using MediatR;

namespace EventPass.Application.Commands.Tokens.Revoke
{
    public class RevokeRefreshTokenByTokenCommand : IRequest
    {
        public string Token { get; set; } = string.Empty;
    }
}
