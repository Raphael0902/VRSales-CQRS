using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Common;
using StorIA.Core.Application.Interfaces.Monitoring;

namespace StorIA.Core.Application.Common.Behaviors
{
    /// <summary>
    /// A MediatR pipeline behavior that adds observability to request handling.
    /// It measures execution duration and creates tracing activities for each request.
    /// </summary>
    /// <typeparam name="TRequest">The type of the MediatR request.</typeparam>
    /// <typeparam name="TResponse">The type of the MediatR response.</typeparam>
    /// <remarks>
    /// This behavior is crucial for monitoring and distributed tracing. It integrates with
    /// both Prometheus (via <see cref="IAppMetrics"/>) for metric collection and OpenTelemetry
    /// (via <see cref="ActivitySource"/>) for tracing.
    /// For every MediatR request that goes through the pipeline, this behavior will:
    /// 1. Start a diagnostic <see cref="Activity"/> to trace the operation's lifecycle.
    /// 2. Use a <see cref="Stopwatch"/> to measure the precise execution time of the downstream handlers.
    /// 3. Record the duration as a histogram metric using <see cref="IAppMetrics"/>.
    /// 4. In case of an exception, it ensures the duration is still recorded and sets the activity's status to 'Error'.
    /// </remarks>
    /// <threadsafety>
    /// This behavior is stateless and thread-safe. It can be safely used as a singleton
    /// in the dependency injection container.
    /// </threadsafety>
    public class ObservabilityPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<ObservabilityPipelineBehavior<TRequest, TResponse>> _logger;
        private readonly IAppMetrics _appMetrics;

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityPipelineBehavior{TRequest, TResponse}"/> class.
        /// </summary>
        /// <param name="logger">A logger for capturing events within the behavior.</param>
        /// <param name="appMetrics">An abstraction for recording application metrics, such as histograms and counters.</param>
        public ObservabilityPipelineBehavior(ILogger<ObservabilityPipelineBehavior<TRequest, TResponse>> logger, IAppMetrics appMetrics)
        {
            _logger = logger;
            _appMetrics = appMetrics;
        }

        /// <summary>
        /// Intercepts a MediatR request to add observability features.
        /// </summary>
        /// <param name="request">The incoming MediatR request.</param>
        /// <param name="next">The delegate representing the next action in the pipeline (the actual handler).</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation, containing the handler's response.</returns>
        /// <exception cref="System.Exception">Rethrows any exception caught from the downstream handlers.</exception>
        /// <performance>
        /// This behavior introduces a small, fixed overhead for each request due to Stopwatch and Activity creation.
        /// This overhead is generally negligible compared to the work done by I/O-bound or CPU-bound handlers
        /// and is essential for production monitoring.
        /// </performance>
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            // Start a new activity for the MediatR request, conforming to OpenTelemetry standards.
            // This allows the request to be visualized as a span in a distributed trace.
            using var activity = Telemetry.Source.StartActivity(requestName, ActivityKind.Internal);
            activity?.SetTag("mediatr.request_name", requestName);

            var stopwatch = Stopwatch.StartNew();
            try
            {
                // Continue to the next handler in the pipeline.
                var response = await next();
                stopwatch.Stop();

                // Record the successful execution duration.
                _appMetrics.RecordMediatrHandlerDuration(requestName, stopwatch.Elapsed.TotalSeconds);
                return response;
            }
            catch (System.Exception ex)
            {
                stopwatch.Stop();
                // Always record the duration, even on failure, to capture latency characteristics of errors.
                _appMetrics.RecordMediatrHandlerDuration(requestName, stopwatch.Elapsed.TotalSeconds);

                // Mark the activity as failed and record the exception message for traceability.
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);

                // Rethrow the original exception to maintain the application's control flow.
                throw;
            }
        }
    }
}
