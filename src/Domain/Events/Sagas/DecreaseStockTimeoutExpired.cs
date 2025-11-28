using System;

namespace StorIA.Core.Domain.Events.Sagas
{
    /// <summary>
    /// Message contract indicating that the stock decrease step in a saga timed out.
    /// </summary>
    /// <param name="CorrelationId">The unique identifier correlating the saga transaction.</param>
    public record DecreaseStockTimeoutExpired(Guid CorrelationId);
}
