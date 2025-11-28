using System;

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to cancel an existing sales order.
    /// </summary>
    /// <param name="SalesOrderId">The unique identifier of the sales order to be canceled.</param>
    /// <param name="UserId">The unique identifier of the user initiating the cancellation.</param>
    /// <remarks>
    /// This command is an immutable record that encapsulates the necessary information to
    /// execute a sales order cancellation. A corresponding MediatR handler will process this command,
    /// applying business rules such as checking the order's status to ensure it can be canceled.
    /// </remarks>
    public record CancelSalesOrderCommand(Guid SalesOrderId, Guid UserId) : IRequest;
}
