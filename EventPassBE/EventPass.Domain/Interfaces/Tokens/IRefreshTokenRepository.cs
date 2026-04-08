using EventPass.Domain.Entities.Token;

namespace EventPass.Domain.Interfaces.Tokens
{
    public interface IRefreshTokenRepository
    {
        public Task AddRefreshTokenAsync(RefreshToken token, CancellationToken cancellationToken);
        public Task<RefreshToken> GetByTokenAsync(string token, CancellationToken cancellationToken);
        public Task RevokeByTokenAsync(string token, CancellationToken cancellationToken);
        public Task RevokeAllByUserIdAsync(int userId, CancellationToken cancellationToken);
        public Task<int> RemoveExpiredAsync(DateTime utcNow, CancellationToken cancellationToken);
    }
}
