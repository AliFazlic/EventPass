using EventPass.Domain.Entities.Token;
using EventPass.Domain.Interfaces.Tokens;
using EventPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPass.Infrastructure.Repositories.Tokens
{
    public class RefreshTokenRepository: IRefreshTokenRepository
    {
        private readonly EventPassDbContext _context;

        public RefreshTokenRepository(EventPassDbContext context)
        {
            _context = context;
        }

        public async Task AddRefreshTokenAsync(RefreshToken token, CancellationToken cancellationToken)
        {
            _context.RefreshTokens.Add(token);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<RefreshToken> GetByTokenAsync(string token, CancellationToken cancellationToken)
        {
            var response = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
            if (response == null) return null;
            return response;
        }

        public async Task RevokeByTokenAsync(string token, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return;
            }

            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);

            if (storedToken == null)
            {
                return;
            }

            _context.RefreshTokens.Remove(storedToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task RevokeAllByUserIdAsync(int userId, CancellationToken cancellationToken)
        {
            var userTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId)
                .ToListAsync(cancellationToken);

            if (userTokens.Count == 0)
            {
                return;
            }

            _context.RefreshTokens.RemoveRange(userTokens);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> RemoveExpiredAsync(DateTime utcNow, CancellationToken cancellationToken)
        {
            var expiredTokens = await _context.RefreshTokens
                .Where(rt => rt.ExpiryDate <= utcNow)
                .ToListAsync(cancellationToken);

            if (expiredTokens.Count == 0)
            {
                return 0;
            }

            _context.RefreshTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync(cancellationToken);

            return expiredTokens.Count;
        }

    }
}
