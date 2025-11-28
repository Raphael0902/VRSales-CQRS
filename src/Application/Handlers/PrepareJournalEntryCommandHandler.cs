using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using MassTransit;

using MediatR;

using StorIA.Core.Application.Financials.Commands;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles the <see cref="PrepareJournalEntryCommand"/> to create and dispatch a standardized
    /// journal entry for a sales order.
    /// </summary>
    /// <remarks>
    /// This handler encapsulates the accounting logic for sales. It translates a high-level event
    /// (an order being billed) into a specific, balanced, double-entry accounting transaction.
    /// It looks up the predefined system accounts for "Accounts Receivable" and "Sales Revenue",
    /// constructs a <see cref="CreateJournalEntryCommand"/> with the correct debit and credit lines,
    /// and sends it to the message bus for processing by the corresponding handler (and saga).
    /// </remarks>
    public class PrepareJournalEntryCommandHandler : IRequestHandler<PrepareJournalEntryCommand>
    {
        private readonly IAccountReadModelRepository _accountRepository;
        private readonly IBus _bus;
        private const string AccountsReceivableAccountName = "Contas a Receber";
        private const string SalesRevenueAccountName = "Receita de Vendas";

        public PrepareJournalEntryCommandHandler(IAccountReadModelRepository accountRepository, IBus bus)
        {
            _accountRepository = accountRepository;
            _bus = bus;
        }

        /// <summary>
        /// Handles the command to prepare and dispatch a journal entry.
        /// </summary>
        /// <param name="request">The command containing the high-level transaction details.</param>
        /// <param name="cancellationToken">A token for cancellation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the required system accounts are not configured.</exception>
        public async Task Handle(PrepareJournalEntryCommand request, CancellationToken cancellationToken)
        {
            var accountsReceivable = await _accountRepository.GetAccountByNameAsync(AccountsReceivableAccountName);
            var salesRevenue = await _accountRepository.GetAccountByNameAsync(SalesRevenueAccountName);

            if (accountsReceivable == null || salesRevenue == null)
            {
                throw new InvalidOperationException($"Could not find required system accounts: '{AccountsReceivableAccountName}' or '{SalesRevenueAccountName}'.");
            }

            var command = new CreateJournalEntryCommand(
                request.TenantId,
                DateTime.UtcNow,
                $"Journal entry for billed sales order {request.OrderId}",
                new List<CreateJournalEntryCommand.TransactionLine>
                {
                    new CreateJournalEntryCommand.TransactionLine(accountsReceivable.Id, request.TotalAmount, 0),
                    new CreateJournalEntryCommand.TransactionLine(salesRevenue.Id, 0, request.TotalAmount)
                })
            {
                CorrelationId = request.CorrelationId
            };

            await _bus.Send(command, cancellationToken);
        }
    }
}
