using EventPass.Application.Commands.Payments.Create;
using EventPass.Application.DTOs.OrderDTOs;
using EventPass.Domain.Entities.Orders;
using EventPass.Domain.Entities.Payments;
using EventPass.Domain.Interfaces.Orders;

namespace EventPass.Application.Tests.Security
{
    public class CreatePaymentCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldUseOrderTotalAmount_WhenCreatingPayment()
        {
            var ordersRepository = new FakeOrdersRepository
            {
                OrderToReturn = new Order
                {
                    Id = 7,
                    TotalAmount = 199.50m,
                    UserID = 3
                }
            };
            var paymentsRepository = new FakePaymentsRepository();
            var handler = new CreatePaymentCommandHandler(paymentsRepository, ordersRepository);

            var command = new CreatePaymentCommand
            {
                Dto = new CreatePaymentDto
                {
                    Method = "Card",
                    Status = true,
                    TransactionDate = new DateTime(2026, 4, 1, 10, 0, 0, DateTimeKind.Utc),
                    OrderId = 7
                },
                RequestingUserId = 3
            };

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(199.50m, result.Amount);
            Assert.Equal(199.50m, paymentsRepository.LastAddedPayment?.Amount);
            Assert.Equal(7, result.OrderId);
        }

        [Fact]
        public async Task Handle_ShouldReturnNull_WhenOrderDoesNotExist()
        {
            var ordersRepository = new FakeOrdersRepository
            {
                OrderToReturn = null
            };
            var paymentsRepository = new FakePaymentsRepository();
            var handler = new CreatePaymentCommandHandler(paymentsRepository, ordersRepository);

            var result = await handler.Handle(new CreatePaymentCommand
            {
                Dto = new CreatePaymentDto
                {
                    Method = "Card",
                    Status = true,
                    TransactionDate = DateTime.UtcNow,
                    OrderId = 999
                },
                RequestingUserId = 3
            }, CancellationToken.None);

            Assert.Null(result);
            Assert.Null(paymentsRepository.LastAddedPayment);
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorizedAccessException_WhenOrderDoesNotBelongToRequestingUser()
        {
            var ordersRepository = new FakeOrdersRepository
            {
                OrderToReturn = new Order
                {
                    Id = 11,
                    TotalAmount = 55m,
                    UserID = 9
                }
            };
            var paymentsRepository = new FakePaymentsRepository();
            var handler = new CreatePaymentCommandHandler(paymentsRepository, ordersRepository);

            var command = new CreatePaymentCommand
            {
                Dto = new CreatePaymentDto
                {
                    Method = "Card",
                    Status = true,
                    TransactionDate = DateTime.UtcNow,
                    OrderId = 11
                },
                RequestingUserId = 3
            };

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => handler.Handle(command, CancellationToken.None));
            Assert.Null(paymentsRepository.LastAddedPayment);
        }

        private sealed class FakeOrdersRepository : IOrdersRepository
        {
            public Order? OrderToReturn { get; set; }

            public Task<Order> GetOrderByIdAsync(int id, CancellationToken cancellationToken = default)
            {
                return Task.FromResult(OrderToReturn!);
            }

            public Task<IEnumerable<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }

            public Task<Order> AddOrderAsync(Order order, CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }

            public Task<bool> DeleteOrderAsync(int id, CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }
        }

        private sealed class FakePaymentsRepository : IPaymentsRepository
        {
            public Payment? LastAddedPayment { get; private set; }

            public Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(int id, CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }

            public Task<IEnumerable<Payment>> GetAllPaymentsAsync(CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }

            public Task<Payment> AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
            {
                LastAddedPayment = payment;
                payment.Id = 123;
                return Task.FromResult(payment);
            }

            public Task<bool> DeletePaymentAsync(int id, CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }

            public Task<Payment> GetPaymentByIdAsync(int id, CancellationToken cancellationToken = default)
            {
                throw new NotImplementedException();
            }
        }
    }
}
