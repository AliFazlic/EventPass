using EventPass.Domain.Entities.Users;

namespace EventPass.Domain.Interfaces.Services
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(User user, CancellationToken cancellationToken = default);
    }
}
