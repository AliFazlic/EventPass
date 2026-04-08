using MediatR;

public record RegisterUserCommand(
    string Name,
    string Surname,
    string Email,
    string Password,
    string RecaptchaToken
) : IRequest<int>;