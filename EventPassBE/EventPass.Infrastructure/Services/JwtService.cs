using EventPass.Domain.Entities.Users;
using EventPass.Domain.Interfaces.Services;
using EventPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;
    private readonly EventPassDbContext _context;

    public JwtService(IConfiguration config, EventPassDbContext context)
    {
        _config = config;
        _context = context;
    }

    public async Task<string> GenerateTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        var userDb = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == user.Email.ToLower(), cancellationToken);

        var tokenUser = userDb ?? user;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, tokenUser.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, tokenUser.Email),
            new Claim(ClaimTypes.Role, tokenUser.Role?.Name ?? "User")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
