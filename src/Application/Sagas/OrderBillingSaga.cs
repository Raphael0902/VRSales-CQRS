using System;
using System.Collections.Generic;

using MassTransit;

using MediatR;

using Polly;
using Polly.Retry;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Financials.Commands;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Sagas;
using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Core.Application.Sagas
{
    public class OrderBillingSaga : MassTransitStateMachine<OrderBillingSagaState>
    {
        private readonly IMediator _mediator;
        private readonly AsyncRetryPolicy _retryPolicy;

        // Define the states of the saga
        public State Billed { get; private set; } = null!;
        public State StockDecreased { get; private set; } = null!;
        public State JournalEntryCreated { get; private set; } = null!;
        public State CompensatingStock { get; private set; } = null!;
        public State CompensatingOrder { get; private set; } = null!;

        // Define the events that trigger state transitions
        public Event<SalesOrderBilledEvent> OrderBilledEvent { get; private set; } = null!;
        public Event<StockDecreased> StockDecreasedEvent { get; private set; } = null!;
        public Event<DecreaseStockFailed> StockDecreaseFailedEvent { get; private set; } = null!;
        public Event<JournalEntryCreated> JournalEntryCreatedEvent { get; private set; } = null!;
        public Event<CreateJournalEntryFailed> JournalEntryFailedEvent { get; private set; } = null!;
        public Event<StockIncreased> StockIncreasedEvent { get; private set; } = null!;

        // Define timeout events
        public Event<DecreaseStockTimeoutExpired> DecreaseStockTimeoutExpired { get; private set; } = null!;
        public Event<CreateJournalEntryTimeoutExpired> CreateJournalEntryTimeoutExpired { get; private set; } = null!;

        public Schedule<OrderBillingSagaState, DecreaseStockTimeoutExpired> DecreaseStockTimeout { get; private set; } = null!;
        public Schedule<OrderBillingSagaState, CreateJournalEntryTimeoutExpired> CreateJournalEntryTimeout { get; private set; } = null!;


        public OrderBillingSaga(IMediator mediator)
        {
            _mediator = mediator;
            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

            InstanceState(x => x.CurrentState);

            Event(() => OrderBilledEvent, e => e.CorrelateById(context => context.Message.AggregateId));
            Event(() => StockDecreasedEvent, e => e.CorrelateById(context => context.Message.CorrelationId));
            Event(() => StockDecreaseFailedEvent, e => e.CorrelateById(context => context.Message.CorrelationId));
            Event(() => JournalEntryCreatedEvent, e => e.CorrelateById(context => context.Message.CorrelationId));
            Event(() => JournalEntryFailedEvent, e => e.CorrelateById(context => context.Message.CorrelationId));
            Event(() => DecreaseStockTimeoutExpired, e => e.CorrelateById(context => context.Message.CorrelationId));
            Event(() => CreateJournalEntryTimeoutExpired, e => e.CorrelateById(context => context.Message.CorrelationId));

            Initially(
                When(OrderBilledEvent)
                    .Then(context =>
                    {
                        context.Saga.OrderId = context.Message.AggregateId;
                        context.Saga.TenantId = context.Message.TenantId;
                        context.Saga.CustomerId = context.Message.CustomerId;
                        context.Saga.UserId = context.Message.UserId;
                        context.Saga.TotalAmount = context.Message.TotalAmount;
                        context.Saga.LineItems = context.Message.LineItems;
                        context.Saga.RequestId = context.Message.RequestId; // For idempotency
                    })
                    .Send(context => new DecreaseStockCommand(
                        context.Saga.OrderId,
                        context.Saga.UserId,
                        context.Saga.LineItems.ConvertAll(li => new DecreaseStockCommand.StockItem(li.ItemId, li.Quantity))
                    )
                    { RequestId = context.Saga.RequestId })
                    .Schedule(DecreaseStockTimeout, context => new DecreaseStockTimeoutExpired(context.Saga.CorrelationId), context => TimeSpan.FromSeconds(30))
                    .TransitionTo(Billed)
            );

            During(Billed,
                When(StockDecreasedEvent)
                    .Unschedule(DecreaseStockTimeout)
                    .Then(async context =>
                    {
                        await _retryPolicy.ExecuteAsync(async () =>
                        {
                            await _mediator.Send(new PrepareJournalEntryCommand(
                                context.Saga.TenantId,
                                context.Saga.OrderId,
                                context.Saga.TotalAmount,
                                context.Saga.CorrelationId
                            ));
                        });
                    })
                    .Schedule(CreateJournalEntryTimeout, context => new CreateJournalEntryTimeoutExpired(context.Saga.CorrelationId), context => TimeSpan.FromSeconds(30))
                    .TransitionTo(StockDecreased),
                When(StockDecreaseFailedEvent)
                    .Unschedule(DecreaseStockTimeout)
                    .Then(context => context.Saga.FailureReason = context.Message.Reason)
                    .Send(context => new CancelSalesOrderCommand(context.Saga.OrderId, context.Saga.UserId))
                    .TransitionTo(CompensatingOrder),
                When(DecreaseStockTimeoutExpired)
                    .Then(context => context.Saga.FailureReason = "Timeout waiting for stock decrease confirmation.")
                    .Send(context => new CancelSalesOrderCommand(context.Saga.OrderId, context.Saga.UserId))
                    .TransitionTo(CompensatingOrder)
            );

            During(StockDecreased,
                When(JournalEntryCreatedEvent)
                    .Unschedule(CreateJournalEntryTimeout)
                    .Then(context => Console.WriteLine($"Saga for order {context.Saga.OrderId} completed successfully."))
                    .Finalize(),
                When(JournalEntryFailedEvent)
                    .Unschedule(CreateJournalEntryTimeout)
                    .Then(context => context.Saga.FailureReason = context.Message.Reason)
                    .Send(context => new IncreaseStockCommand(
                        context.Saga.OrderId,
                        context.Saga.UserId,
                        context.Saga.LineItems.ConvertAll(li => new IncreaseStockCommand.StockItem(li.ItemId, li.Quantity))
                     ))
                    .TransitionTo(CompensatingStock),
                When(CreateJournalEntryTimeoutExpired)
                    .Then(context => context.Saga.FailureReason = "Timeout waiting for journal entry creation.")
                    .Send(context => new IncreaseStockCommand(
                        context.Saga.OrderId,
                        context.Saga.UserId,
                        context.Saga.LineItems.ConvertAll(li => new IncreaseStockCommand.StockItem(li.ItemId, li.Quantity))
                     ))
                    .TransitionTo(CompensatingStock)
            );

            During(CompensatingStock,
                 When(StockIncreasedEvent)
                    .Send(context => new CancelSalesOrderCommand(context.Saga.OrderId, context.Saga.UserId))
                    .TransitionTo(CompensatingOrder)
            );
        }
    }
}
