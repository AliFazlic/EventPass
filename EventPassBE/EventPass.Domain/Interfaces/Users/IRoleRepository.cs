using EventPass.Domain.Entities.Users;

namespace EventPass.Domain.Interfaces.Users
{
    public interface IRoleRepository
    {
        Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken);
    }
}
