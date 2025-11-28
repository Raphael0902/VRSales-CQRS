using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using ClickHouse.Client.Copy;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Models;

namespace Storia.Analytics.Processor.Persistence;

/// <summary>
/// Provides a high-performance ClickHouse implementation for the analytics repository.
/// Leverages the `ClickHouseBulkCopy` API to stream data directly into the database, minimizing round-trips.
/// </summary>
/// <remarks>
/// This implementation assumes the ClickHouse server is reachable and the target tables (`events_raw`, `fact_sales`)
/// already exist with schemas matching the object arrays defined in the bulk methods.
/// </remarks>
/// <threadsafety>
/// This class is thread-safe for stateless operations, but <see cref="ClickHouseBulkCopy"/> instances
/// are created per-operation to ensure isolation.
/// </threadsafety>
public class ClickHouseAnalyticsRepository : IAnalyticsRepository
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ClickHouseAnalyticsRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClickHouseAnalyticsRepository"/> class.
    /// </summary>
    /// <param name="configuration">
    /// The application configuration, used to retrieve the "ClickHouse" connection string.
    /// </param>
    /// <param name="logger">
    /// The logger instance for diagnostic tracing.
    /// </param>
    /// <exception cref="System.ArgumentNullException">Thrown if any dependency is null.</exception>
    public ClickHouseAnalyticsRepository(IConfiguration configuration, ILogger<ClickHouseAnalyticsRepository> logger)
    {
        _configuration = configuration ?? throw new System.ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new System.ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Maps <see cref="RawEventDto"/> properties to the `events_raw` table columns:
    /// `EventId`, `EventType`, `OccurredOn`, `RawEvent`.
    /// </remarks>
    /// <performance>
    /// Uses batching with a size of 10,000 rows.
    /// Performs a single network request per batch.
    /// </performance>
    public async Task BulkInsertRawEventsAsync(IEnumerable<RawEventDto> events, CancellationToken cancellationToken)
    {
        // Internal rationale: Check for connection string early to fail fast.
        var connectionString = _configuration.GetConnectionString("ClickHouse");
        if (string.IsNullOrEmpty(connectionString))
        {
            _logger.LogError("Critical: ClickHouse connection string is missing or empty.");
            throw new System.InvalidOperationException("ClickHouse connection string is not configured.");
        }

        // Defensive coding: Handle empty collections gracefully to avoid unnecessary connection overhead.
        if (events == null || !events.Any())
        {
            return;
        }

        using var bulkCopy = new ClickHouseBulkCopy(connectionString)
        {
            DestinationTableName = "events_raw",
            BatchSize = 10000,
            // Column mapping must match the order in the data array below.
            ColumnNames = new[] { "EventId", "EventType", "OccurredOn", "RawEvent" }
        };

        var dataToInsert = events.Select(e => new object[]
        {
            e.EventId,
            e.EventType,
            e.OccurredOn,
            e.RawEventPayload
        });

        var eventCount = dataToInsert.Count();
        _logger.LogInformation("Starting bulk insert of {EventCount} events into ClickHouse.", eventCount);

        try
        {
            await bulkCopy.WriteToServerAsync(dataToInsert, cancellationToken);
            _logger.LogInformation("Successfully completed bulk insert of {EventCount} events.", eventCount);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Failed to insert batch of {EventCount} events into ClickHouse.", eventCount);
            // Re-throw to allow the retry policy (Polly) in the consumer to trigger.
            throw;
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Maps <see cref="FactSale"/> properties to the `fact_sales` table columns.
    /// </remarks>
    /// <performance>
    /// Similar performance characteristics to <see cref="BulkInsertRawEventsAsync"/>.
    /// Designed for high-volume ingestion.
    /// </performance>
    public async Task BulkInsertFactSalesAsync(IEnumerable<FactSale> sales, CancellationToken cancellationToken)
    {
        var connectionString = _configuration.GetConnectionString("ClickHouse");
        if (string.IsNullOrEmpty(connectionString))
        {
            _logger.LogError("Critical: ClickHouse connection string is missing or empty.");
            throw new System.InvalidOperationException("ClickHouse connection string is not configured.");
        }

        if (sales == null || !sales.Any())
        {
            return;
        }

        using var bulkCopy = new ClickHouseBulkCopy(connectionString)
        {
            DestinationTableName = "fact_sales",
            BatchSize = 10000,
            ColumnNames = new[] { "CustomerId", "ProductId", "OrderId", "UnitPrice", "Quantity", "TotalAmount", "DiscountAmount", "SaleDate", "IngestedAt" }
        };

        var dataToInsert = sales.Select(s => new object[]
        {
            s.CustomerId,
            s.ProductId,
            s.OrderId,
            s.UnitPrice,
            s.Quantity,
            s.TotalAmount,
            s.DiscountAmount,
            s.SaleDate,
            s.IngestedAt
        });

        var saleCount = dataToInsert.Count();
        _logger.LogInformation("Starting bulk insert of {SaleCount} sale records into ClickHouse.", saleCount);

        try
        {
            await bulkCopy.WriteToServerAsync(dataToInsert, cancellationToken);
            _logger.LogInformation("Successfully completed bulk insert of {SaleCount} sale records.", saleCount);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Failed to insert batch of {SaleCount} sale records into ClickHouse.", saleCount);
            throw;
        }
    }
}
