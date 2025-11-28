using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Message contract indicating that a request to decrease stock failed.
    /// </summary>
    /// <param name="CorrelationId">The saga correlation identifier.</param>
    /// <param name="Reason">The reason for the failure (e.g., "Insufficient Stock").</param>
    public record DecreaseStockFailed(Guid CorrelationId, string Reason);
}
