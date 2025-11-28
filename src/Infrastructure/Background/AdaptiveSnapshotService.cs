using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Settings;

namespace StorIA.Infrastructure.Background
{
    /// <summary>
    /// Background service that optimizes aggregate loading performance by intelligently creating snapshots.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Heuristic Strategy:</b>
    /// Instead of snapshotting purely on event count (naive approach), this service combines:
    /// <list type="bullet">
    /// <item><b>Version Delta:</b> Number of events since last snapshot.</item>
    /// <item><b>Read Frequency:</b> How often the aggregate is loaded (Hot vs Cold).</item>
    /// </list>
    /// Only "Hot" aggregates that have grown significantly are snapshotted, saving storage and compute.
    /// </para>
    /// </remarks>
    public class AdaptiveSnapshotService : BackgroundService
    {
        private readonly ILogger<AdaptiveSnapshotService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly SnapshotSettings _snapshotSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdaptiveSnapshotService"/>.
        /// </summary>
        public AdaptiveSnapshotService(ILogger<AdaptiveSnapshotService> logger, IServiceProvider serviceProvider, IOptions<SnapshotSettings> snapshotSettings)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _snapshotSettings = snapshotSettings.Value;
        }

        /// <summary>
        /// Periodically analyzes aggregate metrics and triggers snapshot creation commands.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Adaptive Snapshot Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Adaptive Snapshot Service running. Analyzing aggregates for snapshotting with VersionThreshold={VersionThreshold} and ReadFrequencyThreshold={ReadFrequencyThreshold}", _snapshotSettings.VersionThreshold, _snapshotSettings.ReadFrequencyThreshold);

                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var eventStore = scope.ServiceProvider.GetRequiredService<IEventStore>();
                        var readTracker = scope.ServiceProvider.GetRequiredService<IReadFrequencyTracker>();
                        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                        // 1. Filter by Version Delta (High storage/replay cost)
                        var versionCandidates = await eventStore.GetAggregatesNeedingSnapshotsAsync(_snapshotSettings.VersionThreshold);

                        if (versionCandidates.Any())
                        {
                            // 2. Filter by Read Frequency (High access cost)
                            var readFrequencies = await readTracker.GetReadFrequenciesAsync(versionCandidates);

                            var finalCandidates = readFrequencies
                                .Where(kvp => kvp.Value >= _snapshotSettings.ReadFrequencyThreshold)
                                .Select(kvp => kvp.Key);

                            if (finalCandidates.Any())
                            {
                                _logger.LogInformation("Found {Count} aggregates meeting both version and read frequency thresholds.", finalCandidates.Count());
                                foreach (var aggregateId in finalCandidates)
                                {
                                    if (stoppingToken.IsCancellationRequested) break;

                                    _logger.LogInformation("Sending CreateSnapshotForAggregateCommand for highly active aggregate {AggregateId}.", aggregateId);
                                    // Send command to Application layer to perform the snapshot logic
                                    await mediator.Send(new CreateSnapshotForAggregateCommand(aggregateId), stoppingToken);
                                }
                            }
                            else
                            {
                                _logger.LogInformation("No aggregates met the read frequency threshold of {Threshold}.", _snapshotSettings.ReadFrequencyThreshold);
                            }
                        }
                        else
                        {
                            _logger.LogInformation("No aggregates currently meet the event version threshold of {Threshold} events.", _snapshotSettings.VersionThreshold);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred in the Adaptive Snapshot Service.");
                }

                // Wait for the next cycle
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }

            _logger.LogInformation("Adaptive Snapshot Service is stopping.");
        }
    }
}
