using EventPass.Application.Queries.Orders.GetById;
using EventPass.Domain.Entities.Orders;
using EventPass.Domain.Interfaces.Orders;

namespace EventPass.Application.Tests.Security
{
    public class GetOrderByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnNull_WhenUserIsNotOwnerAndNotAdmin()
        {
            var repository = new FakeOrdersRepository
            {
                OrderToReturn = new Order
                {
                    Id = 42,
                    UserID = 99,
                    PaymentMethod = "Card",
                    BillingAddress = "A",
                    ShippingAddress = "B"
                }
            };
            var handler = new GetOrderByIdQueryHandler(repository);

            var result = await handler.Handle(new GetOrderByIdQuery
            {
                Id = 42,
                RequestingUserId = 1,
                IsAdmin = false
            }, CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task Handle_ShouldReturnOrder_WhenUserIsOwner()
        {
            var repository = new FakeOrdersRepository
            {
                OrderToReturn = new Order
                {
                    Id = 42,
                    UserID = 1,
                    TotalAmount = 10m,
                    PaymentMethod = "Card",
                    BillingAddress = "A",
                    ShippingAddress = "B"
                }
            };
            var handler = new GetOrderByIdQueryHandler(repository);

            var result = await handler.Handle(new GetOrderByIdQuery
            {
                Id = 42,
                RequestingUserId = 1,
                IsAdmin = false
            }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(42, result.Id);
            Assert.Equal(1, result.UserId);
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
    }
}
