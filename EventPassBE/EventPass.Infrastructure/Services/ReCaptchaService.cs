using EventPass.Domain.Interfaces.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EventPass.Infrastructure.Services
{
    public class ReCaptchaService : IReCaptchaService
    {
        private readonly HttpClient _httpClient;
        private readonly string _secretKey;
        private readonly string _verificationUrl;
        private readonly ILogger<ReCaptchaService> _logger;

        public ReCaptchaService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<ReCaptchaService> logger)
        {
            _httpClient = httpClient;
            _secretKey = configuration["ReCaptcha:SecretKey"]
                ?? throw new ArgumentNullException("ReCaptcha SecretKey is not configured");
            _verificationUrl = configuration["ReCaptcha:VerificationUrl"]
                ?? "https://www.google.com/recaptcha/api/siteverify";
            _logger = logger;
        }

        public async Task<bool> VerifyTokenAsync(string token, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("reCAPTCHA token is empty");
                return false;
            }

            var requestData = new Dictionary<string, string>
            {
                { "secret", _secretKey },
                { "response", token }
            };

            var content = new FormUrlEncodedContent(requestData);
            var response = await _httpClient.PostAsync(_verificationUrl, content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("reCAPTCHA API returned status:  {StatusCode}", response.StatusCode);
                return false;
            }

            var jsonResponse = await response.Content.ReadAsStringAsync(cancellationToken);

            // ← LOGUJ CIJELI RESPONSE
            _logger.LogInformation("reCAPTCHA API Response: {Response}", jsonResponse);

            var result = JsonSerializer.Deserialize<ReCaptchaResponse>(jsonResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (result == null)
            {
                _logger.LogError("Failed to deserialize reCAPTCHA response");
                return false;
            }

            if (!result.Success)
            {
                _logger.LogWarning("reCAPTCHA verification failed.  Error codes: {ErrorCodes}",
                    string.Join(", ", result.ErrorCodes ?? Array.Empty<string>()));
            }

            return result.Success;
        }

        private class ReCaptchaResponse
        {
            public bool Success { get; set; }

            [JsonPropertyName("error-codes")]
            public string[]? ErrorCodes { get; set; }
        }
    }
}