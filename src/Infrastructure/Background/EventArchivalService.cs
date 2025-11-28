using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Background
{
    /// <summary>
    /// A background service that moves old event data from the primary operational database ("Hot Storage")
    /// to a cheaper, long-term archive ("Cold Storage"), such as Blob Storage.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Retention Policy:</b>
    /// Moves events older than 1 year.
    /// </para>
    /// <para>
    /// <b>Safety Mechanism:</b>
    /// Only archives events for aggregates that have a valid Snapshot.
    /// This ensures that the aggregate can still be loaded quickly from the snapshot without needing the archived history.
    /// </para>
    /// </remarks>
    public class EventArchivalService : BackgroundService
    {
        private readonly ILogger<EventArchivalService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private const int ArchivalAgeInDays = 365; // Archive events older than one year

        /// <summary>
        /// Initializes a new instance of the <see cref="EventArchivalService"/>.
        /// </summary>
        public EventArchivalService(ILogger<EventArchivalService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Executes the archival job daily.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Event Archival Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                // Run the archival process once a day
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
                if (stoppingToken.IsCancellationRequested) break;

                _logger.LogInformation("Event Archival Service is running.");

                try
                {
                    await ArchiveEventsAsync(_serviceProvider, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred in the Event Archival Service.");
                }
            }
            _logger.LogInformation("Event Archival Service is stopping.");
        }

        private async Task ArchiveEventsAsync(IServiceProvider serviceProvider, CancellationToken stoppingToken)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var archiver = scope.ServiceProvider.GetRequiredService<IEventArchiver>();

            var archivalCutoffDate = DateTime.UtcNow.AddDays(-ArchivalAgeInDays);
            _logger.LogInformation("Looking for archivable events older than {CutoffDate}.", archivalCutoffDate);

            // Safety Check: Identify aggregates that have at least one snapshot.
            // We can safely remove their old history because we can restore state from the snapshot.
            var aggregatesWithSnapshots = await context.Snapshots
                .Select(s => s.AggregateId)
                .Distinct()
                .ToListAsync(stoppingToken);

            if (!aggregatesWithSnapshots.Any())
            {
                _logger.LogInformation("No aggregates with snapshots found. No events to archive.");
                return;
            }

            // Find candidates
            var eventsToArchive = await context.StoredEvents
                .Where(e => aggregatesWithSnapshots.Contains(e.AggregateId))
                .Where(e => e.Timestamp < archivalCutoffDate)
                .ToListAsync(stoppingToken);

            if (!eventsToArchive.Any())
            {
                _logger.LogInformation("No events older than the cutoff date found to archive.");
                return;
            }

            _logger.LogInformation("Found {Count} events to archive.", eventsToArchive.Count);

            // 1. Copy to Cold Storage
            await archiver.ArchiveEventsAsync(eventsToArchive);

            // 2. Delete from Hot Storage
            context.StoredEvents.RemoveRange(eventsToArchive);
            await context.SaveChangesAsync(stoppingToken);

            _logger.LogInformation("Successfully archived {Count} events to cold storage.", eventsToArchive.Count);
        }
    }
}
