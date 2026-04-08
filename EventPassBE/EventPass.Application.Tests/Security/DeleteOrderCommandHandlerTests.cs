using EventPass.Application.Commands.Orders.Delete;
using EventPass.Domain.Entities.Orders;
using EventPass.Domain.Interfaces.Orders;

namespace EventPass.Application.Tests.Security
{
    public class DeleteOrderCommandHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnFalse_WhenUserIsNotOwnerAndNotAdmin()
        {
            var repository = new FakeOrdersRepository
            {
                OrderToReturn = new Order { Id = 11, UserID = 2 }
            };
            var handler = new DeleteOrderCommandHandler(repository);

            var result = await handler.Handle(new DeleteOrderCommand
            {
                Id = 11,
                RequestingUserId = 1,
                IsAdmin = false
            }, CancellationToken.None);

            Assert.False(result);
            Assert.Null(repository.DeletedOrderId);
        }

        [Fact]
        public async Task Handle_ShouldDelete_WhenUserIsOwner()
        {
            var repository = new FakeOrdersRepository
            {
                OrderToReturn = new Order { Id = 11, UserID = 1 }
            };
            var handler = new DeleteOrderCommandHandler(repository);

            var result = await handler.Handle(new DeleteOrderCommand
            {
                Id = 11,
                RequestingUserId = 1,
                IsAdmin = false
            }, CancellationToken.None);

            Assert.True(result);
            Assert.Equal(11, repository.DeletedOrderId);
        }

        private sealed class FakeOrdersRepository : IOrdersRepository
        {
            public Order? OrderToReturn { get; set; }
            public int? DeletedOrderId { get; private set; }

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
                DeletedOrderId = id;
                return Task.FromResult(true);
            }
        }
    }
}
