using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles the <see cref="CreateSnapshotForAggregateCommand"/> to manually create and save a snapshot
    /// for an aggregate root.
    /// </summary>
    /// <remarks>
    /// This handler is a maintenance utility in an Event Sourcing system. It loads the specified
    /// aggregate (currently hardcoded to <see cref="Item"/> for simplicity), creates a snapshot of its
    /// current state, and saves it to the event store. This optimizes future loads of the aggregate.
    /// In a real system, this handler would be more generic to handle any type of aggregate.
    /// </remarks>
    public class CreateSnapshotForAggregateCommandHandler : IRequestHandler<CreateSnapshotForAggregateCommand>
    {
        private readonly IAggregateRepository<Item> _itemRepository;
        private readonly IEventStore _eventStore;

        public CreateSnapshotForAggregateCommandHandler(IAggregateRepository<Item> itemRepository, IEventStore eventStore)
        {
            _itemRepository = itemRepository;
            _eventStore = eventStore;
        }

        /// <summary>
        /// Handles the command to create a snapshot.
        /// </summary>
        /// <param name="request">The command containing the ID of the aggregate to snapshot.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Handle(CreateSnapshotForAggregateCommand request, CancellationToken cancellationToken)
        {
            // Load the aggregate by replaying its events.
            var item = await _itemRepository.GetByIdAsync(request.AggregateId);
            if (item != null && item.Id != Guid.Empty)
            {
                // Create a snapshot from the aggregate's current state.
                var snapshot = item.CreateSnapshot();
                if (snapshot != null)
                {
                    // Save the snapshot to the event store.
                    await _eventStore.SaveSnapshotAsync(snapshot, typeof(Item));
                }
            }
        }
    }
}
