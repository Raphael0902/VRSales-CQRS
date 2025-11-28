using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Storage.Internal;
using Microsoft.EntityFrameworkCore.Storage;

using Polly;

namespace StorIA.Infrastructure.Persistence.SqlServer;

/// <summary>
/// A custom EF Core execution strategy that decorates the default SQL Server strategy
/// with a Polly <see cref="IAsyncPolicy"/> to handle transient database errors.
/// </summary>
/// <remarks>
/// <para>
/// This strategy employs the Decorator pattern to extend the <see cref="SqlServerRetryingExecutionStrategy"/>.
/// It injects a Polly policy into the async execution pipeline, providing advanced resilience features
/// like circuit breaking or complex retry logic that goes beyond the standard EF Core capabilities.
/// </para>
/// <para>
/// <strong>Important:</strong> The Polly policy is ONLY applied to asynchronous operations (<see cref="ExecuteAsync{TState,TResult}"/>).
/// Synchronous operations delegate directly to the underlying EF Core strategy without additional Polly resilience.
/// </para>
/// </remarks>
/// <threadsafety>
/// This class is stateless and thread-safe, provided the injected <see cref="IAsyncPolicy"/> is thread-safe.
/// </threadsafety>
public class PollyExecutionStrategy : IExecutionStrategy
{
    private readonly IExecutionStrategy _efStrategy;
    private readonly IAsyncPolicy _retryPolicy;

    /// <summary>
    /// Initializes a new instance of the <see cref="PollyExecutionStrategy"/> class.
    /// </summary>
    /// <param name="dependencies">
    /// The execution strategy dependencies required by the underlying <see cref="SqlServerRetryingExecutionStrategy"/>.
    /// Must not be null.
    /// </param>
    /// <param name="retryPolicy">
    /// The Polly policy to apply to asynchronous operations.
    /// typically a retry or circuit-breaker policy. Must not be null.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Thrown if <paramref name="dependencies"/> or <paramref name="retryPolicy"/> is null.
    /// </exception>
    public PollyExecutionStrategy(ExecutionStrategyDependencies dependencies, IAsyncPolicy retryPolicy)
    {
        // RATIONALE:
        // We create an instance of the standard SqlServerRetryingExecutionStrategy here
        // to delegate the actual work. We act as a middleware to wrap calls with Polly.
        if (dependencies == null) throw new ArgumentNullException(nameof(dependencies));

        _efStrategy = new SqlServerRetryingExecutionStrategy(dependencies);
        _retryPolicy = retryPolicy ?? throw new ArgumentNullException(nameof(retryPolicy));
    }

    /// <summary>
    /// Gets a value indicating whether this strategy will retry the operation on failure.
    /// </summary>
    /// <value>
    /// <c>true</c> if the underlying strategy is configured to retry; otherwise, <c>false</c>.
    /// </value>
    public bool RetriesOnFailure => _efStrategy.RetriesOnFailure;

    /// <summary>
    /// Executes the specified operation synchronously.
    /// </summary>
    /// <remarks>
    /// This method delegates directly to the underlying EF Core strategy.
    /// <strong>Polly policies are NOT applied here</strong> because the policy is an <see cref="IAsyncPolicy"/>.
    /// </remarks>
    /// <typeparam name="TState">The type of the state used by the operation.</typeparam>
    /// <typeparam name="TResult">The return type of the operation.</typeparam>
    /// <param name="state">The state that will be passed to the operation.</param>
    /// <param name="operation">
    /// The operation to execute. Must not be null.
    /// </param>
    /// <param name="verifySucceeded">
    /// A delegate that tests whether the operation succeeded. Can be null.
    /// </param>
    /// <returns>
    /// The result of the operation.
    /// </returns>
    /// <performance>
    /// Zero additional allocation. Same performance characteristics as the standard EF Core strategy.
    /// </performance>
    public TResult Execute<TState, TResult>(
        TState state,
        Func<DbContext, TState, TResult> operation,
        Func<DbContext, TState, ExecutionResult<TResult>>? verifySucceeded)
    {
        // SYNC PATH:
        // We do not wrap sync calls with the async policy.
        // Users should prefer async methods for resilience.
        return _efStrategy.Execute(state, operation, verifySucceeded);
    }

    /// <summary>
    /// Executes the specified operation asynchronously, wrapping it in the configured Polly policy.
    /// </summary>
    /// <typeparam name="TState">The type of the state used by the operation.</typeparam>
    /// <typeparam name="TResult">The return type of the operation.</typeparam>
    /// <param name="state">The state that will be passed to the operation.</param>
    /// <param name="operation">
    /// The function representing the operation to execute. Must not be null.
    /// </param>
    /// <param name="verifySucceeded">
    /// A delegate that tests whether the operation succeeded. Can be null.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to monitor for cancellation requests.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation. The task result contains the result of the operation.
    /// </returns>
    /// <exception cref="OperationCanceledException">
    /// Thrown if the <paramref name="cancellationToken"/> is cancelled.
    /// </exception>
    /// <performance>
    /// Introduces a minor overhead due to the Polly policy wrapper and async state machine.
    /// However, this is negligible compared to the network I/O of database operations.
    /// </performance>
    public async Task<TResult> ExecuteAsync<TState, TResult>(
        TState state,
        Func<DbContext, TState, CancellationToken, Task<TResult>> operation,
        Func<DbContext, TState, CancellationToken, Task<ExecutionResult<TResult>>>? verifySucceeded,
        CancellationToken cancellationToken = default)
    {
        // RESILIENCE WRAPPER:
        // The operation is wrapped in a lambda and passed to Polly.
        // This ensures that any exception thrown by the EF strategy (which might already have done some retries)
        // is caught by Polly for higher-level handling (e.g. circuit breaking).
        return await _retryPolicy.ExecuteAsync(async () =>
            await _efStrategy.ExecuteAsync(state, operation, verifySucceeded, cancellationToken));
    }
}
