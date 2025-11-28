using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Storia.Analytics.Processor.Models;

namespace Storia.Analytics.Processor.Abstractions;

/// <summary>
/// Defines the contract for the high-throughput persistence layer responsible for storing structured
/// analytics events and facts into a columnar data warehouse (e.g., ClickHouse).
/// </summary>
/// <remarks>
/// This repository is designed for batch operations to maximize insertion performance.
/// It abstracts the underlying database driver and schema details.
/// Implementations handle connection pooling and command execution.
/// </remarks>
/// <threadsafety>
/// Implementations must be thread-safe.
/// </threadsafety>
public interface IAnalyticsRepository
{
    /// <summary>
    /// Persists a batch of raw domain events to the `raw_events` table (or equivalent).
    /// Used for audit trails and replaying transformations.
    /// </summary>
    /// <param name="events">
    /// The collection of <see cref="RawEventDto"/> objects to insert.
    /// Pre-condition: Must not be null. Empty collections should result in a no-op.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to observe for cancellation requests.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous bulk insert operation.
    /// </returns>
    /// <exception cref="System.ArgumentNullException">Thrown if <paramref name="events"/> is null.</exception>
    /// <exception cref="System.OperationCanceledException">Thrown if the operation is canceled.</exception>
    /// <performance>
    /// Optimized for high-throughput batch writes. Do not use for single-row inserts.
    /// </performance>
    Task BulkInsertRawEventsAsync(IEnumerable<RawEventDto> events, CancellationToken cancellationToken);

    /// <summary>
    /// Persists a batch of transformed <see cref="FactSale"/> records to the `fact_sales` table.
    /// </summary>
    /// <param name="sales">
    /// The collection of sales facts to insert.
    /// Pre-condition: Must not be null.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to observe for cancellation requests.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous bulk insert operation.
    /// </returns>
    /// <exception cref="System.ArgumentNullException">Thrown if <paramref name="sales"/> is null.</exception>
    /// <exception cref="System.OperationCanceledException">Thrown if the operation is canceled.</exception>
    Task BulkInsertFactSalesAsync(IEnumerable<FactSale> sales, CancellationToken cancellationToken);
}
