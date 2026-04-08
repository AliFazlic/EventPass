using EventPass.Domain.Interfaces.Tokens;
using MediatR;

namespace EventPass.Application.Commands.Tokens.Revoke
{
    public class RevokeRefreshTokenByTokenCommandHandler : IRequestHandler<RevokeRefreshTokenByTokenCommand>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public RevokeRefreshTokenByTokenCommandHandler(IRefreshTokenRepository refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task Handle(RevokeRefreshTokenByTokenCommand request, CancellationToken cancellationToken)
        {
            await _refreshTokenRepository.RevokeByTokenAsync(request.Token, cancellationToken);
        }
    }
}
