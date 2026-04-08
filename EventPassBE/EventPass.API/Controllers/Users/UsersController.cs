using EventPass.Application.Commands.Tokens.Create;
using EventPass.Application.Commands.Tokens.Revoke;
using EventPass.Application.Commands.Users.Delete;
using EventPass.Application.Commands.Users.Login;
using EventPass.Application.Commands.Users.Register;
using EventPass.Application.Commands.Users.Update;
using EventPass.Application.DTOs.Users;
using EventPass.Application.DTOs.VenueDTOs;
using EventPass.Application.Queries.Tokens;
using EventPass.Application.Queries.Users.GetAll;
using EventPass.Application.Queries.Users.GetByEmail;
using EventPass.Application.Queries.Users.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [EnableRateLimiting("login")]
    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] RegisterUserCommand command)
    {
        var userId = await _mediator.Send(command);
        if (userId == -1)
        {
            return BadRequest(new { Message = "Account already exists with given email." });
        }

        return Ok(new { Message = "User registered successfully", UserId = userId });
    }

    [EnableRateLimiting("login")]
    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        if (result == null)
        {
            return Unauthorized(new { Message = "Invalid name or password." });
        }

        return Ok(result);
    }

    [EnableRateLimiting("login")]
    [HttpPost("refresh")]
    public async Task<ActionResult<RefreshTokenResponseDto>> RefreshToken([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return BadRequest(new { Message = "Refresh token is required." });
        }

        var response = await _mediator.Send(new GetRefreshTokenByTokenQuery { Token = request.RefreshToken }, cancellationToken);
        if (response == null || response.ExpiryDate < DateTime.UtcNow)
        {
            return Unauthorized();
        }

        var user = await _mediator.Send(new GetUserByIdQuery { Id = response.UserId }, cancellationToken);
        if (user == null)
        {
            return Unauthorized();
        }

        var newJwt = await _mediator.Send(new CreateJwtTokenCommand { userId = response.UserId }, cancellationToken);
        var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        await _mediator.Send(new RevokeRefreshTokenByTokenCommand { Token = request.RefreshToken }, cancellationToken);
        await _mediator.Send(new CreateRefreshTokenCommand { token = newRefreshToken, userId = response.UserId }, cancellationToken);

        return Ok(new RefreshTokenResponseDto
        {
            JwtToken = newJwt,
            RefreshToken = newRefreshToken
        });
    }

    [Authorize]
    [EnableRateLimiting("authorized")]
    [HttpPost("logout")]
    public async Task<ActionResult> Logout(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        await _mediator.Send(new RevokeRefreshTokensCommand { UserId = userId }, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("authorized")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResponseUserDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetAllUsersQuery(), ct));
    }

    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("authorized")]
    [HttpGet("userExists")]
    public async Task<ActionResult<bool>> UserExists([FromQuery] string email, CancellationToken ct)
    {
        var user = await _mediator.Send(new GetUserByEmailQuery { email = email }, ct);
        return Ok(user != null);
    }

    [Authorize]
    [EnableRateLimiting("authorized")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResponseUserDto>> GetUserById(int id, CancellationToken ct)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!int.TryParse(userIdClaim, out var requestingUserId))
        {
            return Unauthorized();
        }

        var isAdmin = User.IsInRole("Admin");
        if (!isAdmin && requestingUserId != id)
        {
            return Forbid();
        }

        var response = await _mediator.Send(new GetUserByIdQuery { Id = id }, ct);
        if (response == null)
        {
            return NotFound();
        }

        return Ok(response);
    }

    [Authorize]
    [EnableRateLimiting("authorized")]
    [HttpGet("email/{email}")]
    public async Task<ActionResult<ResponseUserDto>> GetUserByEmail(string email, CancellationToken ct)
    {
        var isAdmin = User.IsInRole("Admin");
        if (!isAdmin)
        {
            var requestingEmail = User.FindFirstValue(ClaimTypes.Email)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Email);

            if (string.IsNullOrWhiteSpace(requestingEmail) ||
                !string.Equals(requestingEmail.Trim(), email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }
        }

        var response = await _mediator.Send(new GetUserByEmailQuery { email = email }, ct);
        if (response == null)
        {
            return NotFound();
        }

        return Ok(response);
    }

    [Authorize]
    [EnableRateLimiting("authorized")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!int.TryParse(userIdClaim, out var requestingUserId))
        {
            return Unauthorized();
        }

        var isAdmin = User.IsInRole("Admin");
        if (!isAdmin && requestingUserId != id)
        {
            return Forbid();
        }

        if (!await _mediator.Send(new DeleteUserCommand { Id = id }, ct))
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize]
    [EnableRateLimiting("authorized")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ResponseVenueDto>> Update(int id, UpdateUserDto userDto, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateUserCommand { Id = id, dto = userDto }, ct);
        return Ok(response);
    }
}
