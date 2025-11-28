using System;

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to manually trigger the creation of a snapshot for a specific aggregate root.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the aggregate root for which to create a snapshot.</param>
    /// <remarks>
    /// In an Event Sourcing system, aggregates are loaded by replaying their entire history of events.
    /// For aggregates with long histories, this can become a performance bottleneck. Snapshots are a
    /// performance optimization that store a complete state of the aggregate at a specific version.
    /// When loading, the system can load the latest snapshot first and then replay only the events
    /// that have occurred since the snapshot was taken.
    ///
    /// This command allows for explicit snapshot creation, which can be useful for administrative
    /// tasks or scheduled maintenance, supplementing any automatic snapshotting strategies.
    /// </remarks>
    public record CreateSnapshotForAggregateCommand(Guid AggregateId) : IRequest;
}
