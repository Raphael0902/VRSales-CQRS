using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MassTransit;

using MediatR;

using StorIA.Core.Application.Financials.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events.Sagas;

namespace StorIA.Core.Application.Financials.Handlers
{
    /// <summary>
    /// Handles the <see cref="CreateJournalEntryCommand"/> by validating the entry and publishing
    /// corresponding integration events for a saga to process.
    /// </summary>
    /// <remarks>
    /// This handler is responsible for the initial validation of a journal entry, ensuring it is balanced
    /// and that all specified accounts exist.
    ///
    /// If validation passes and a correlation ID is present, it publishes a <see cref="JournalEntryCreated"/>
    /// event to a message bus. This event is consumed by a saga that orchestrates the full transaction.
    ///
    /// If validation fails, it publishes a <see cref="CreateJournalEntryFailed"/> event, allowing the
    /// saga to handle the failure gracefully (e.g., by initiating a rollback). This decouples the
    /// command handling from the complex, potentially long-running process of updating financial records.
    /// </remarks>
    public class CreateJournalEntryCommandHandler : IRequestHandler<CreateJournalEntryCommand>
    {
        private readonly IMediator _mediator;
        private readonly IAccountReadModelRepository _accountRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateJournalEntryCommandHandler(IMediator mediator, IAccountReadModelRepository accountRepository, IPublishEndpoint publishEndpoint)
        {
            _mediator = mediator;
            _accountRepository = accountRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var totalDebits = request.Transactions.Sum(t => t.Debit);
                var totalCredits = request.Transactions.Sum(t => t.Credit);

                if (totalDebits != totalCredits)
                {
                    throw new InvalidOperationException("Journal entry is unbalanced. Total debits must equal total credits.");
                }

                var accountIds = request.Transactions.Select(t => t.AccountId).Distinct().ToList();
                var accounts = await _accountRepository.GetAccountsByIdsAsync(accountIds);

                if (accounts.Count() != accountIds.Count)
                {
                    throw new InvalidOperationException("One or more account IDs provided in the journal entry are invalid.");
                }

                // The command is validated. Now, publish the integration event for the saga.
                if (request.CorrelationId != Guid.Empty)
                {
                    var journalEntryEvent = new JournalEntryCreated(request.CorrelationId);
                    await _publishEndpoint.Publish(journalEntryEvent, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                if (request.CorrelationId != Guid.Empty)
                {
                    await _publishEndpoint.Publish(new CreateJournalEntryFailed(request.CorrelationId, ex.Message), cancellationToken);
                }
                else
                {
                    throw;
                }
            }
        }
    }
}
