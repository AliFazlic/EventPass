using EventPass.Domain.Interfaces.Tokens;
using MediatR;

namespace EventPass.Application.Commands.Tokens.Revoke
{
    public class RevokeRefreshTokensCommandHandler : IRequestHandler<RevokeRefreshTokensCommand>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public RevokeRefreshTokensCommandHandler(IRefreshTokenRepository refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task Handle(RevokeRefreshTokensCommand request, CancellationToken cancellationToken)
        {
            await _refreshTokenRepository.RevokeAllByUserIdAsync(request.UserId, cancellationToken);
        }
    }
}
