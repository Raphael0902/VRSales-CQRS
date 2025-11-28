using System;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Domain.Events;

namespace LoggingConnector
{
    /// <summary>
    /// A reference implementation of a connector plugin that subscribes to domain events and logs their details.
    /// This class serves as a blueprint for developing custom integrations within the StorIA platform.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The <see cref="LoggingConnector"/> demonstrates the plugin lifecycle (Start/Stop) and
    /// event consumption via the <see cref="IMessageBroker"/>.
    /// </para>
    /// <para>
    /// Invariants:
    /// <list type="bullet">
    /// <item>Cannot be started if required dependencies are missing (enforced by constructor).</item>
    /// <item>Handles its own subscription lifecycle.</item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// This class is not thread-safe. The <see cref="StartAsync"/> and <see cref="StopAsync"/> methods
    /// are expected to be called serially by the host's plugin manager.
    /// The event handler <see cref="HandleEvent"/> is invoked concurrently by the message broker
    /// and is designed to be stateless and thread-safe.
    /// </threadsafety>
    /// <design>
    /// Designed as a "Sink" connector. It consumes data but does not produce new domain events or
    /// modify system state, making it safe for demonstration and debugging purposes.
    /// </design>
    public class LoggingConnector : IConnector
    {
        private readonly IMessageBroker _messageBroker;
        private readonly ILogger<LoggingConnector> _logger;

        /// <summary>
        /// Gets the unique name of the connector.
        /// </summary>
        /// <value>
        /// Always returns "LoggingConnector".
        /// </value>
        public string Name => "LoggingConnector";

        /// <summary>
        /// Gets the semantic version of the connector.
        /// </summary>
        /// <value>
        /// Current version string (e.g., "1.0.0").
        /// </value>
        public string Version => "1.0.0";

        /// <summary>
        /// Gets the human-readable description of the connector's purpose.
        /// </summary>
        /// <value>
        /// A string describing the logging functionality.
        /// </value>
        public string Description => "A simple connector that logs events to the console.";

        /// <summary>
        /// Gets a value indicating whether the connector is currently active and processing events.
        /// </summary>
        /// <value>
        /// <c>true</c> if <see cref="StartAsync"/> completed successfully; otherwise, <c>false</c>.
        /// </value>
        public bool IsActive { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="LoggingConnector"/> class.
        /// </summary>
        /// <param name="messageBroker">
        /// The message broker infrastructure service used for subscribing to domain events.
        /// Must not be null.
        /// </param>
        /// <param name="logger">
        /// The logger instance for diagnostic output. Must not be null.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown when <paramref name="messageBroker"/> or <paramref name="logger"/> is null.
        /// </exception>
        public LoggingConnector(IMessageBroker messageBroker, ILogger<LoggingConnector> logger)
        {
            _messageBroker = messageBroker ?? throw new ArgumentNullException(nameof(messageBroker));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Activates the connector and establishes event subscriptions.
        /// </summary>
        /// <remarks>
        /// This method subscribes to the <see cref="ItemCreatedEvent"/> on the "logging-connector" queue.
        /// If the subscription fails, the exception is logged, and the connector remains inactive.
        /// </remarks>
        /// <returns>
        /// A <see cref="Task"/> that represents the asynchronous start operation.
        /// </returns>
        /// <exception cref="Exception">
        /// Propagates any exception thrown by the underlying message broker during subscription.
        /// </exception>
        public Task StartAsync()
        {
            _logger.LogInformation("LoggingConnector started. Subscribing to ItemCreatedEvent.");
            try
            {
                // CRITICAL SECTION: Subscription Registration
                // We register the handler before marking the connector as active to ensure
                // no race conditions where the system thinks we are ready but we aren't listening yet.
                _messageBroker.Subscribe<ItemCreatedEvent>("logging-connector", HandleEvent);
                IsActive = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to subscribe to ItemCreatedEvent.");
                IsActive = false;

                // FAULT PROPAGATION:
                // We rethrow so the plugin manager knows this connector failed to start
                // and can handle the failure policy (e.g., retry or disable).
                throw;
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// Deactivates the connector.
        /// </summary>
        /// <remarks>
        /// This method marks the connector as inactive. Note that explicit unsubscription
        /// is not performed here as it is handled by the message broker's consumer lifecycle or
        /// process termination.
        /// </remarks>
        /// <returns>
        /// A <see cref="Task"/> that represents the asynchronous stop operation.
        /// </returns>
        public Task StopAsync()
        {
            _logger.LogInformation("LoggingConnector stopped.");

            // STATE UPDATE:
            // Simply marking as inactive. Pending messages in the queue may still be processed
            // until the broker consumer completely shuts down.
            IsActive = false;

            return Task.CompletedTask;
        }

        /// <summary>
        /// Performs a health check on the connector.
        /// </summary>
        /// <returns>
        /// A <see cref="Task{HealthCheckResult}"/> containing the health status.
        /// Always returns Healthy for this implementation.
        /// </returns>
        /// <performance>
        /// O(1). Returns a static result with zero I/O or computation overhead.
        /// </performance>
        public Task<HealthCheckResult> CheckHealthAsync()
        {
            // DESIGN CHOICE:
            // Since this connector has no external dependencies other than the broker (which is
            // checked separately), it is considered healthy as long as the process is running.
            return Task.FromResult(new HealthCheckResult { IsHealthy = true, Message = "LoggingConnector is healthy." });
        }

        // HANDLER IMPLEMENTATION
        // This method is invoked by the message broker infrastructure when a message arrives.
        // It must be robust against failures to prevent consumer unsubscription.
        private Task HandleEvent(ItemCreatedEvent domainEvent)
        {
            try
            {
                // DEFENSIVE CODING:
                // Although the broker should not deliver nulls, we protect against
                // deserialization failures that could result in a null object.
                if (domainEvent is null)
                {
                    _logger.LogWarning("Received a null event.");
                    return Task.CompletedTask;
                }

                _logger.LogInformation("Event received by LoggingConnector: {EventType} - Item Name: {ItemName}", domainEvent.GetType().Name, domainEvent.Name);
            }
            catch (Exception ex)
            {
                // RESILIENCE PATTERN: Swallow Exception
                // We log the error but do not rethrow. Rethrowing here would likely trigger
                // the broker's retry policy (potentially infinite loops for poison messages)
                // or crash the consumer loop. Since this is just a logging connector,
                // dropping the failed log entry is acceptable.
                _logger.LogError(ex, "Error handling event in LoggingConnector.");
            }
            return Task.CompletedTask;
        }
    }
}
