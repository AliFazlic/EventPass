using EventPass.Domain.Entities.Users;
using EventPass.Domain.Interfaces.Users;
using EventPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPass.Infrastructure.Repositories.Users
{
    public class RoleRepository : IRoleRepository
    {
        private readonly EventPassDbContext _context;

        public RoleRepository(EventPassDbContext context)
        {
            _context = context;
        }

        public async Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);
        }
    }
}
