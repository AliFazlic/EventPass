using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace EventPassFunctions
{
    public class SendOrderConfirmationFunction
    {
        private readonly ILogger _logger;

        public SendOrderConfirmationFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<SendOrderConfirmationFunction>();
        }

        [Function("SendOrderConfirmation")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("SendOrderConfirmation function triggered.");

            OrderConfirmationRequest? body = null;

            try
            {
                body = await JsonSerializer.DeserializeAsync<OrderConfirmationRequest>(
                    req.Body,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to deserialize request body: {Message}", ex.Message);
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Invalid request body.");
                return badResponse;
            }

            if (body == null || string.IsNullOrWhiteSpace(body.Email))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("Email is required.");
                return badResponse;
            }

            // Simulate sending confirmation email (log only — no external email provider needed)
            _logger.LogInformation(
                "ORDER CONFIRMATION | To: {Email} | Event: {EventName} | Order #{OrderId} | Amount: {TotalAmount} | Date: {Date}",
                body.Email,
                body.EventName ?? "N/A",
                body.OrderId,
                body.TotalAmount,
                DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            );

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json");
            await response.WriteStringAsync(JsonSerializer.Serialize(new
            {
                success = true,
                message = $"Order confirmation processed for {body.Email}",
                orderId = body.OrderId
            }));

            return response;
        }
    }

    public record OrderConfirmationRequest(
        string Email,
        string? EventName,
        int OrderId,
        decimal TotalAmount
    );
}
