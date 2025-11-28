using System;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Message contract indicating that a stock decrease operation has completed in a saga context.
    /// </summary>
    /// <param name="CorrelationId">The unique identifier correlating the saga transaction.</param>
    public record StockDecreased(Guid CorrelationId);
}
