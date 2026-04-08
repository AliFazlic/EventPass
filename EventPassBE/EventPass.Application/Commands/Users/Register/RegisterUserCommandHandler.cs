using EventPass.Domain.Entities.Users;
using EventPass.Domain.Interfaces.Users;
using EventPass.Domain.Interfaces.Security;
using MediatR;

namespace EventPass.Application.Commands.Users.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, int>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IReCaptchaService _reCaptchaService;

        public RegisterUserCommandHandler(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IPasswordHasher passwordHasher,
            IReCaptchaService reCaptchaService)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
            _reCaptchaService = reCaptchaService;
        }

        public async Task<int> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var isCaptchaValid = await _reCaptchaService.VerifyTokenAsync(request.RecaptchaToken, cancellationToken);
            if (!isCaptchaValid)
            {
                throw new InvalidOperationException("reCAPTCHA verification failed.  Please try again.");
            }

            var existing = await _userRepository.GetUserByEmailAsync(request.Email, cancellationToken);
            if (existing != null) return -1;

            var (hash, salt) = _passwordHasher.HashPassword(request.Password);
            var userRole = await _roleRepository.GetByNameAsync("User", cancellationToken);
            if (userRole == null)
            {
                throw new InvalidOperationException("Default role 'User' is not configured.");
            }

            var user = new User
            {
                Name = request.Name,
                Surname = request.Surname,
                Email = request.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                IsActive = true,
                RegistrationDate = DateTime.UtcNow,
                RoleID = userRole.Id
            };

            await _userRepository.AddUserAsync(user, cancellationToken);
            return user.Id;
        }
    }
}
