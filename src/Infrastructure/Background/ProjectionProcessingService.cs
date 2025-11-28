using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events;
using StorIA.Infrastructure.Projections;

namespace StorIA.Infrastructure.Background
{
    /// <summary>
    /// Background service that subscribes to the projection stream and updates Read Models asynchronously.
    /// This decouples the write side (Command) from the read side (Query), enabling eventual consistency.
    /// </summary>
    public class ProjectionProcessingService : BackgroundService
    {
        private readonly ILogger<ProjectionProcessingService> _logger;
        private readonly IMessageBroker _messageBroker;
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectionProcessingService"/>.
        /// </summary>
        public ProjectionProcessingService(
            ILogger<ProjectionProcessingService> logger,
            IMessageBroker messageBroker,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _messageBroker = messageBroker;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Subscribes to the "storia.projections" topic.
        /// </summary>
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Projection Processing Service is starting.");

            // Subscribe to the dedicated projection queue.
            // When an event is received, we invoke the central ReadModelProjector.
            _messageBroker.Subscribe<IDomainEvent>("storia.projections", async domainEvent =>
            {
                _logger.LogInformation("Received event {EventName} for projection processing.", domainEvent.GetType().Name);

                using (var scope = _serviceProvider.CreateScope())
                {
                    // Create a new scope to resolve scoped dependencies (DbContext, etc.)
                    var readModelProjector = scope.ServiceProvider.GetRequiredService<IReadModelProjector>();

                    // Route the event to all registered projections.
                    await readModelProjector.Project(domainEvent);
                }
            });

            return Task.CompletedTask;
        }
    }
}
