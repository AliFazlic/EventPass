namespace EventPass.Application.DTOs.Users
{
    public class RefreshTokenResponseDto
    {
        public string JwtToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
