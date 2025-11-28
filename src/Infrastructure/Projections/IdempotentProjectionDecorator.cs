using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Projections
{
    /// <summary>
    /// Decorator that ensures projections are idempotent (safe to retry).
    /// This is critical in eventual consistency scenarios where the same message might be delivered multiple times.
    /// </summary>
    /// <typeparam name="T">The event type.</typeparam>
    /// <remarks>
    /// <para>
    /// <b>Mechanism:</b>
    /// Uses a deduplication table (`ProcessedEvents`) in the same transaction as the projection update.
    /// If the event ID already exists in the table, the operation is skipped.
    /// </para>
    /// </remarks>
    public class IdempotentProjectionDecorator<T> : IProjection<T> where T : IDomainEvent
    {
        private readonly IProjection<T> _decorated;
        private readonly AppDbContext _dbContext;
        private readonly ILogger<IdempotentProjectionDecorator<T>> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="IdempotentProjectionDecorator{T}"/>.
        /// </summary>
        /// <param name="decorated">The inner projection logic.</param>
        /// <param name="dbContext">Database context for the deduplication check.</param>
        /// <param name="logger">Logger.</param>
        public IdempotentProjectionDecorator(
            IProjection<T> decorated,
            AppDbContext dbContext,
            ILogger<IdempotentProjectionDecorator<T>> logger)
        {
            _decorated = decorated;
            _dbContext = dbContext;
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task Handle(T @event)
        {
            // 1. Check Deduplication Table
            if (await _dbContext.ProcessedEvents.AnyAsync(e => e.Id == @event.EventId))
            {
                _logger.LogInformation("Duplicate event discarded: {EventId}", @event.EventId);
                return;
            }

            // 2. Transactional Update
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                await _decorated.Handle(@event);

                // Record as processed
                _dbContext.ProcessedEvents.Add(new ProcessedEvent { Id = @event.EventId, ProcessedOnUtc = DateTime.UtcNow });

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
