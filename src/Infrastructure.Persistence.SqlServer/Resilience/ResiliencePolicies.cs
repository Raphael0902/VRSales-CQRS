using System;
using System.Net.Sockets;

using Microsoft.Extensions.Logging;

using Polly;
using Polly.Retry;

namespace StorIA.Infrastructure.Persistence.SqlServer.Resilience;

/// <summary>
/// Defines standard Polly resilience policies for SQL Server operations.
/// </summary>
/// <remarks>
/// Centralizes the definition of retry logic to ensure consistent behavior across the application.
/// These policies are designed to handle transient faults typical in cloud and network environments.
/// </remarks>
public static class ResiliencePolicies
{
    /// <summary>
    /// The canonical name for the database retry policy.
    /// </summary>
    public const string DatabaseRetryPolicy = "DatabaseRetryPolicy";

    /// <summary>
    /// Creates an asynchronous retry policy configured for transient database errors.
    /// </summary>
    /// <typeparam name="TResult">The type of the result produced by the operation.</typeparam>
    /// <param name="logger">
    /// The logger used to record warnings when retries occur. Must not be null.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncPolicy{TResult}"/> configured with exponential backoff.
    /// </returns>
    /// <remarks>
    /// <para>
    /// <strong>Handled Exceptions:</strong>
    /// <list type="bullet">
    /// <item><description><see cref="Microsoft.Data.SqlClient.SqlException"/>: Covers standard SQL errors (timeouts, deadlocks, connection drops).</description></item>
    /// <item><description><see cref="SocketException"/>: Covers network-level connectivity issues.</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// <strong>Strategy:</strong>
    /// Uses Exponential Backoff: 2s, 4s, 8s. Total retries: 3.
    /// This prevents thundering herd problems during outages.
    /// </para>
    /// </remarks>
    public static IAsyncPolicy<TResult> GetDatabaseRetryPolicy<TResult>(ILogger logger)
    {
        return Policy<TResult>
            .Handle<Microsoft.Data.SqlClient.SqlException>()
            .Or<SocketException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), // EXPONENTIAL BACKOFF: 2^1=2s, 2^2=4s, 2^3=8s
                onRetry: (result, timespan, retryCount, context) =>
                {
                    // TELEMETRY:
                    // We log a warning for each retry to allow operators to detect instability.
                    // The CorrelationId helps trace the request across the distributed system.
                    logger.LogWarning(result.Exception,
                        "DATABASE ERROR. Retrying in {SleepDuration}. Attempt {RetryCount}. CorrelationId: {CorrelationId}",
                        timespan, retryCount, context.CorrelationId);
                });
    }
}
