using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Domain.Entities.Orders;
using EventPass.Domain.Interfaces.Orders;
using EventPass.Domain.Interfaces.Tickets;
using EventPass.Domain.Interfaces.Users;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace EventPass.Application.Commands.Orders.Create
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ResponseOrderDto>
    {
        private readonly IOrdersRepository _repository;
        private readonly ITicketTypeRepository _ticketTypeRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CreateOrderCommandHandler> _logger;

        public CreateOrderCommandHandler(
            IOrdersRepository repository,
            ITicketTypeRepository ticketTypeRepository,
            IUserRepository userRepository,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<CreateOrderCommandHandler> logger)
        {
            _repository = repository;
            _ticketTypeRepository = ticketTypeRepository;
            _userRepository = userRepository;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ResponseOrderDto> Handle(CreateOrderCommand command, CancellationToken ct)
        {
            if (command.Dto.Items == null || command.Dto.Items.Count == 0)
            {
                throw new InvalidOperationException("Order must contain at least one item.");
            }

            decimal totalAmount = 0m;
            foreach (var item in command.Dto.Items)
            {
                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException("Each order item must have a quantity greater than zero.");
                }

                var ticketType = await _ticketTypeRepository.GetTicketTypeByIdAsync(item.TicketTypeId, ct);
                if (ticketType == null)
                {
                    throw new InvalidOperationException($"Ticket type {item.TicketTypeId} does not exist.");
                }

                if (ticketType.EventID != item.EventId)
                {
                    throw new InvalidOperationException($"Ticket type {item.TicketTypeId} does not belong to event {item.EventId}.");
                }

                totalAmount += ticketType.Price * item.Quantity;
            }

            var newOrder = new Order
            {
                OrderDate = command.Dto.OrderDate == default ? DateTime.UtcNow : command.Dto.OrderDate.ToUniversalTime(),
                TotalAmount = totalAmount,
                PaymentStatus = command.Dto.PaymentStatus,
                PaymentMethod = command.Dto.PaymentMethod,
                BillingAddress = command.Dto.BillingAddress,
                ShippingAddress = command.Dto.ShippingAddress,
                TransactionNumber = command.Dto.TransactionNumber,
                UserID = command.UserId
            };

            var createdOrder = await _repository.AddOrderAsync(newOrder, ct);

            // Fire-and-forget: notify Azure Function (serverless) to send order confirmation
            _ = NotifyOrderConfirmationAsync(createdOrder, ct);

            return new ResponseOrderDto
            {
                Id = createdOrder.Id,
                OrderDate = createdOrder.OrderDate,
                TotalAmount = createdOrder.TotalAmount,
                PaymentStatus = createdOrder.PaymentStatus,
                PaymentMethod = createdOrder.PaymentMethod,
                BillingAddress = createdOrder.BillingAddress,
                ShippingAddress = createdOrder.ShippingAddress,
                TransactionNumber = createdOrder.TransactionNumber,
                UserId = createdOrder.UserID ?? 0
            };
        }

        private async Task NotifyOrderConfirmationAsync(Order order, CancellationToken ct)
        {
            try
            {
                var functionUrl = _configuration["AzureFunctions:SendOrderConfirmationUrl"];
                if (string.IsNullOrWhiteSpace(functionUrl))
                {
                    _logger.LogWarning("AzureFunctions:SendOrderConfirmationUrl is not configured. Skipping order confirmation notification.");
                    return;
                }

                if (!order.UserID.HasValue)
                {
                    _logger.LogWarning("Cannot send confirmation email because order {OrderId} has no user.", order.Id);
                    return;
                }

                var user = await _userRepository.GetUserByIdAsync(order.UserID.Value, ct);
                if (user == null || string.IsNullOrWhiteSpace(user.Email))
                {
                    _logger.LogWarning("Cannot send confirmation email for order {OrderId}: user/email not found.", order.Id);
                    return;
                }

                var payload = new
                {
                    email = user.Email,
                    eventName = "EventPass Order",
                    orderId = order.Id,
                    totalAmount = order.TotalAmount
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var client = _httpClientFactory.CreateClient("AzureFunctions");
                var response = await client.PostAsync(functionUrl, content, ct);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Order confirmation notification sent successfully for Order #{OrderId}.", order.Id);
                }
                else
                {
                    _logger.LogWarning("Order confirmation notification returned {StatusCode} for Order #{OrderId}.", response.StatusCode, order.Id);
                }
            }
            catch (Exception ex)
            {
                // Never fail the main order creation because of notification failure
                _logger.LogError(ex, "Failed to send order confirmation notification for Order #{OrderId}.", order.Id);
            }
        }
    }
}
