Below is a single, comprehensive reference document you can use to design, implement and operate a C# API built on Event Sourcing + CQRS with “extreme” engineering discipline. It is exhaustive and practical. Read selective sections or use the TOC to jump.

# Table of Contents

1. Executive summary
2. Core engineering principles (code quality, modules, API minimalism)
3. High-level architecture: ES + CQRS for ultra-resilient APIs
4. Domain design: aggregates, events, value objects, invariants
5. Implementation patterns in C# (structure, code examples)
6. Messaging, consistency, outbox, sagas, and idempotency
7. Persistence: event stores, snapshots, projections, versioning
8. Performance engineering (data layout, allocations, SIMD)
9. Security & secrets handling (defenses in depth)
10. Observability, logging, tracing, metrics, and runbooks
11. Testing, CI, contracts, mutational testing, chaos
12. Deployment, operational considerations, backups, GDPR/retention
13. Governance, documentation, code review checklist
14. Appendix: short reference snippets and reading list

---

# 1 — Executive summary

Build systems as layered, minimal-API assemblies. Prefer small, testable units with explicit boundaries. Use Event Sourcing for write model durability and auditability. Use CQRS to separate read-optimized projections from complex domain behavior. Instrument aggressively. Measure before optimizing. Validate at boundaries, handle errors explicitly, document `unsafe` and low-level code. For an actionable template, see Jason Taylor’s Clean Architecture template for .NET. ([GitHub][1])

---

# 2 — Core engineering principles

* **API minimalism.** Expose behavior, not data. Commands express intent. Queries return materialized views.
* **Single responsibility per module.** One reason to change. Keep high cohesion and low coupling. Group domain, application, infra, and api layers in projects.
* **Explicit invariants and contracts.** Document preconditions, postconditions and invariants on types and public APIs. Use comments and unit tests that assert invariants.
* **Prefer pure functions.** Keep side effects at edges. Make domain logic pure and deterministic.
* **Small public surface area.** Use `internal` and `private` liberally. Only minimal API points should cross modules.
* **Auditable `unsafe`.** If `unsafe` or low-level interop is necessary, isolate in a module with thorough tests and an audit doc.
* **Measure first.** Profile before micro-optimizing. Use metrics to justify complexity.

---

# 3 — High-level architecture: Event Sourcing + CQRS

* **Write model**: commands → aggregates → append events to an event store. Aggregate enforces invariants and produces domain events.
* **Event store**: append-only, immutable events as the source of truth. Use durable event stores built for ES. EventStoreDB is purpose-built for this. ([Kurrent Docs][2])
* **Read model**: projections materialize fast queryable views. They are built asynchronously from events.
* **Message bus**: integration and async communication via a message broker or service bus (MassTransit, NServiceBus, Kafka). Use Sagas or process managers for long-running transactions and cross-aggregate workflows. ([masstransit.io][3])
* **Boundary patterns**: outbox for transactional messaging, idempotent handlers, optimistic concurrency for aggregates.

Architectural levers: partition by aggregate type, shard write load, scale read model separately, keep command-handling synchronous and short, and push heavy queries to specialized projections.

---

# 4 — Domain design: aggregates, events, value objects

* **Value objects** are immutable, equality by value. Use `record` for convenience in C# 9+.
* **Entities** have identities, lifecycle, and equality by identity.
* **Aggregate**: a consistency boundary. Keep aggregate methods small and expressive (`Apply` and `Handle`). Avoid large aggregates that span many invariants.
* **Events** must be small, explicit, versioned, serializable, and immutable. Use semantic names (`OrderPlaced`, not `Evt1`). Keep backward-compatibility rules documented.

Design rule of thumb: prefer many small aggregates over fewer large ones. Model invariants inside aggregates only when they must be strongly consistent.

---

# 5 — Implementation patterns in C#

## Project layout (single-repo, multi-project)

```
/src
  /MyApp.Api           // Controllers, DI bootstrap, minimal wiring
  /MyApp.Application   // Commands, queries, handlers, DTOs
  /MyApp.Domain        // Aggregates, value objects, domain events
  /MyApp.Infrastructure// Event store adapters, message bus, projections
/tests
  /MyApp.Domain.Tests
  /MyApp.Application.Tests
  /MyApp.Integration.Tests
```

Follow .NET coding conventions. Enforce with analyzers and formatters. ([Microsoft Learn][4])

## Domain aggregate pattern (example)

```csharp
// Domain primitive: value object
public sealed record Money(decimal Amount, string Currency);

// Domain event
public record OrderPlaced(Guid OrderId, Guid CustomerId, Money Total, DateTime OccurredAt);

// Aggregate root
public class Order : AggregateRoot // small base class stores uncommitted events
{
    public Guid Id { get; private set; }
    public Money Total { get; private set; }
    public bool IsPlaced { get; private set; }

    private Order() { } // for deserialization/replay

    public static Order Create(Guid id, Guid customerId, Money total)
    {
        var o = new Order();
        o.ApplyChange(new OrderPlaced(id, customerId, total, DateTime.UtcNow));
        return o;
    }

    private void Apply(OrderPlaced e)
    {
        Id = e.OrderId;
        Total = e.Total;
        IsPlaced = true;
    }
}
```

## Aggregate base (append-only event recording)

```csharp
public abstract class AggregateRoot
{
    private readonly List<object> _changes = new();
    public int Version { get; private set; } = -1;

    protected void ApplyChange(object @event)
    {
        // call Apply(event) by convention: domain aggregate has Apply(Event) method
        ((dynamic)this).Apply((dynamic)@event);
        _changes.Add(@event);
    }

    public IReadOnlyCollection<object> GetUncommittedEvents() => _changes.AsReadOnly();
    public void ClearUncommittedEvents() => _changes.Clear();

    // Rehydrate from events
    public void LoadsFromHistory(IEnumerable<object> history)
    {
        foreach (var e in history)
        {
            ((dynamic)this).Apply((dynamic)e);
            Version++;
        }
    }
}
```

## Command handler sample with MediatR

Use MediatR or your own mediator. Microsoft docs show MediatR as a pragmatic choice in microservice app layers. ([Microsoft Learn][5])

```csharp
public class PlaceOrderCommand : IRequest<Result>
{
    public Guid OrderId { get; init; }
    public Guid CustomerId { get; init; }
    public Money Total { get; init; }
}

public class PlaceOrderHandler : IRequestHandler<PlaceOrderCommand, Result>
{
    private readonly IEventStore _store;

    public PlaceOrderHandler(IEventStore store) => _store = store;

    public async Task<Result> Handle(PlaceOrderCommand request, CancellationToken ct)
    {
        var order = Order.Create(request.OrderId, request.CustomerId, request.Total);
        await _store.AppendEventsAsync("order-" + request.OrderId, order.GetUncommittedEvents(), expectedVersion: -1, ct);
        order.ClearUncommittedEvents();
        return Result.Success();
    }
}
```

---

# 6 — Messaging, consistency, outbox, sagas, idempotency

* **Outbox pattern**: write events and outgoing messages in same DB transaction. A separate process publishes the outbox. This avoids distributed transactions.
* **Idempotent handlers**: always make consumers idempotent. Use dedup keys, idempotency tokens in messages.
* **Sagas / Process managers**: coordinate across services and perform compensations. Use proven frameworks like MassTransit or NServiceBus for saga patterns; they provide saga persistence and durable state. ([masstransit.io][3])
* **Atomicity**: do not rely on message buses to make write operations transactional. Use outbox or transactional outbox with local storage.

---

# 7 — Persistence: event stores, snapshots, projections, versioning

* **Event store selection**: choose a purpose-built store (EventStoreDB) or build an append-only layer on a durable store. EventStoreDB has first-class support for streams, projections, and subscriptions. ([Kurrent Docs][2])
* **Append semantics**: always append events with an expected version to detect concurrency conflicts. Handle `WrongExpectedVersion` by retry/backoff or map to domain concurrency errors.
* **Snapshots**: use snapshots for hot aggregates with long event histories. Snapshot frequency must be empirically chosen by profiling.
* **Projection model**: implement projection handlers as idempotent consumers that apply events to read stores (SQL, Elastic, Redis). Keep projections rebuildable. Keep schema migrations and projection code in source control.
* **Event versioning**: use additive changes when possible. Include a `schemaVersion` or name-based versioning strategy. Maintain migration scripts for projections to replay/upgrade.

---

# 8 — Performance engineering (practical C# levers)

Profile. Then optimize hot paths. Key C#/.NET levers:

* **Avoid unnecessary allocations**. Use `Span<T>`, `ReadOnlySpan<T>` and `Memory<T>` for buffer slices and parsing. Use `ArrayPool<T>` to reuse buffers.
* **Prefer value types for tiny objects** only when semantically correct and to avoid GC pressure. `ref struct` for stack-only data.
* **Use `in` / `ref` / `readonly struct`** to avoid copies for large structs.
* **Minimize boxing**. Avoid `object`-based event envelopes for hot paths. Use strongly-typed handlers or generic dispatch.
* **Asynchronous patterns**: prefer `ValueTask` for high-throughput synchronous-hot async methods. Use `Task` only when necessary.
* **SIMD / hardware intrinsics**: use `System.Numerics.Vector<T>` or hardware intrinsics for tight numeric loops. .NET exposes hardware intrinsics and the runtime continues to gain performance improvements; consult the .NET performance devblogs for platform features and JIT improvements. ([Microsoft for Developers][6])
* **I/O batching**: batch writes to event store where possible and tune append sizes.
* **Serialization**: use fast, schema-stable serializers (System.Text.Json with source gen, or protobuf for interop). Avoid reflection-heavy serializers on the hot path.

---

# 9 — Security & secrets handling

* **Defense in depth**: validate on the edge, enforce authN/authZ, limit privileges, and protect secrets centrally. Use principle of least privilege across services.
* **Secrets**: never store secrets in code or config. Use a secret store (Vault, Azure Key Vault). Rotate keys frequently. See OWASP secrets management guidelines. ([cheatsheetseries.owasp.org][7])
* **Secure coding**: follow Microsoft’s secure coding guidelines for .NET. Validate input, avoid dangerous APIs, and treat deserialization as a risk surface. ([Microsoft Learn][8])
* **Constant-time comparisons**: use length-constant comparison routines for HMACs and secrets to avoid timing attacks.
* **Zeroize**: zero buffers that hold secrets when leaving scope. Use `MemoryMarshal` / `Span` or OS-level secure primitives when needed.
* **Transport**: enforce TLS everywhere. Use mTLS between services if trust boundaries require it.
* **Audit & rotate**: log security-relevant events, audit access, and enforce automated rotation.

---

# 10 — Observability, logging, tracing, metrics, and runbooks

* **Structured logging**: always log structured events (key/value) rather than freeform text. Use `ILogger` abstraction and a sink like Serilog for persistence. Combine logs with trace context. Best practice: correlate logs and traces through a correlation id. ([joyfulprogramming.com][9])
* **Distributed tracing**: instrument with OpenTelemetry. Connect traces to logs and metrics to get full request context. Use context propagation for async boundaries.
* **Metrics**: expose Prometheus-style metrics for request latency, event lag, queue length, projection lag, and consumer error rates. Alert on SLO breaches.
* **Runbooks**: for each alert include diagnosis steps, playbook commands, and rollback options.

---

# 11 — Testing, CI, mutation testing, chaos

* **Unit tests**: test pure domain logic exhaustively. Use Arrange-Act-Assert and test invariants.
* **Property-based testing**: use FsCheck or QuickCheck-style libs for invariants across many inputs.
* **Integration tests**: run with ephemeral containers (EventStore, Kafka) and real messaging. Tests must assert eventual consistency by retry-with-timeout using deterministic conditions.
* **Contract tests**: consumer-driven contract tests to avoid integration surprises between services.
* **Mutation testing**: run Stryker.NET to measure test suite effectiveness.
* **Chaos & resilience tests**: exercise retries, partitioning, and network failures in staging.

---

# 12 — Deployment and operational concerns

* **Event retention & GDPR**: keep the event log as the source of truth but design data erasure patterns (compaction, redaction) to meet legal needs. Document erasure semantics.
* **Backups & recovery**: back up event stores and transaction logs. Test restore frequently.
* **Schema migration for projections**: support replay/projection rebuilds. Keep migration scripts and snapshot compatibility in CI.
* **Capacity planning**: measure event append rate, read projection rebuild time, and plan shards accordingly.
* **Security ops**: rotate service credentials and automate secret rollouts.

---

# 13 — Governance and documentation

* **API contract**: publish OpenAPI for queries and contract documents for messages.
* **Module README**: every project should include purpose, invariants, public APIs, and common pitfalls.
* **`unsafe` doc**: for each low-level module document why `unsafe` is used, the invariants it depends on, and tests that cover it.
* **Code reviews**: enforce strict code reviews for domain changes, event shape changes, and stateful migration logic.

---

# 14 — Checklist (practical short checklist to ship safely)

* [ ] Domain invariants documented and covered by tests.
* [ ] Event schema version strategy defined.
* [ ] Outbox implemented for transactional messaging or compensating sagas.
* [ ] Idempotency and deduplication implemented for consumers.
* [ ] Projections rebuild tested and automated.
* [ ] Structured logging with trace correlation and OpenTelemetry in place. ([Last9][10])
* [ ] Secrets in secret store, not code. ([cheatsheetseries.owasp.org][7])
* [ ] Performance profile baseline exists and targets set. ([Microsoft for Developers][11])

---

# Appendix — Quick code & operational snippets

## Append events with expected version (EventStoreDB style)

```csharp
// pseudo: adapt to chosen client
await eventStoreClient.AppendToStreamAsync(
    streamName: $"order-{order.Id}",
    expectedRevision: expectedVersion, // -1 for new
    events: order.GetUncommittedEvents().Select(e => ToEventData(e)));
```

## Projection handler (idempotent)

```csharp
public class OrderProjection
{
    // idempotency via lastProcessedEventPosition or dedup
    public async Task Handle(OrderPlaced ev)
    {
        if (AlreadyProcessed(ev)) return;
        await upsertOrderView(ev.OrderId, ev.Total);
        MarkProcessed(ev);
    }
}
```

---

# Recommended reading (starter list)

* Clean Architecture template and guidance (Jason Taylor). ([GitHub][1])
* EventStoreDB docs and tutorials (Event Store). ([Kurrent Docs][2])
* Microsoft microservices and DDD + MediatR guidance. ([Microsoft Learn][5])
* .NET performance devblog (performance improvements and runtime features). ([Microsoft for Developers][11])
* Serilog + OpenTelemetry integration examples for structured logs and tracing. ([Last9][10])
* OWASP Secrets Management and secure coding guidelines. ([cheatsheetseries.owasp.org][7])

---

# Final notes (practical rules to enforce immediately)

1. **Measure before you optimize.** Profile. Set SLOs. Target the hot paths. ([Microsoft for Developers][11])
2. **Design for rebuildability.** Always be able to rebuild projections from events.
3. **Keep domain pure.** Side effects at edges only. Fewer surprises.
4. **Document everything** that is non-obvious: event versions, snapshot policy, idempotency keys, and reasons for `unsafe`.

