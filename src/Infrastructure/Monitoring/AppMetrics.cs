using Prometheus;

using StorIA.Core.Application.Interfaces.Monitoring;

namespace StorIA.Infrastructure.Monitoring
{
    /// <summary>
    /// Implementation of application metrics using Prometheus.
    /// Exposes counters and histograms to be scraped by a Prometheus server.
    /// </summary>
    public class AppMetrics : IAppMetrics
    {
        // Core Business Metrics
        private static readonly Counter SalesOrdersCreated = Metrics
            .CreateCounter("storia_sales_orders_created_total", "Total number of sales orders created.");

        // Infrastructure Metrics
        private static readonly Histogram MediatrHandlerDuration = Metrics
            .CreateHistogram("storia_mediatr_handler_duration_seconds", "Histogram of MediatR handler execution duration.",
                new HistogramConfiguration
                {
                    LabelNames = new[] { "handler" }
                });

        /// <summary>
        /// Histogram for overall HTTP request duration.
        /// </summary>
        public static readonly Histogram RequestDuration = Metrics
            .CreateHistogram("storia_http_request_duration_seconds", "Histogram of HTTP request durations.",
                new HistogramConfiguration
                {
                    LabelNames = new[] { "method", "endpoint" }
                });

        // Scripting Metrics
        private static readonly Counter ScriptExecutionCounter = Metrics
            .CreateCounter("storia_script_execution_total", "Total script executions.",
                new CounterConfiguration
                {
                    LabelNames = new[] { "language", "hook_point", "status" }
                });

        private static readonly Histogram ScriptExecutionDuration = Metrics
            .CreateHistogram("storia_script_execution_duration_ms", "Histogram of script execution durations.",
                new HistogramConfiguration
                {
                    LabelNames = new[] { "language", "hook_point" }
                });

        /// <inheritdoc/>
        public void IncrementSalesOrdersCreated()
        {
            SalesOrdersCreated.Inc();
        }

        /// <inheritdoc/>
        public void RecordMediatrHandlerDuration(string handlerName, double duration)
        {
            MediatrHandlerDuration.WithLabels(handlerName).Observe(duration);
        }

        /// <inheritdoc/>
        public void IncrementScriptExecution(string language, string hookPoint, string status)
        {
            ScriptExecutionCounter.WithLabels(language, hookPoint, status).Inc();
        }

        /// <inheritdoc/>
        public void RecordScriptExecutionTime(string language, string hookPoint, long durationMs)
        {
            ScriptExecutionDuration.WithLabels(language, hookPoint).Observe(durationMs);
        }
    }
}
