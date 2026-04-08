using EventPass.Domain.Interfaces.Orders;
using MediatR;

namespace EventPass.Application.Commands.Payments.Delete
{
    public class DeletePaymentCommandHandler: IRequestHandler<DeletePaymentCommand, bool>
    {
        IPaymentsRepository _repository;
        
        public DeletePaymentCommandHandler(IPaymentsRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeletePaymentCommand command, CancellationToken cancellationToken)
        {
            var payment = await _repository.GetPaymentByIdAsync(command.Id, cancellationToken);
            if (payment == null)
            {
                return false;
            }

            var ownerId = payment.Order?.UserID;
            if (!command.IsAdmin && ownerId != command.RequestingUserId)
            {
                return false;
            }

            return await _repository.DeletePaymentAsync(command.Id, cancellationToken);
        }
    }
}
