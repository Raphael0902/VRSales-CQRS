# Domain Layer

The `Domain` layer is the absolute center of the Clean Architecture. It represents the heart of the business, containing the enterprise-wide logic and the types that model the business domain. This layer is the most stable and independent part of the application.

## Responsibilities

This layer's sole responsibility is to encapsulate the most fundamental business rules and data structures. It is a pure representation of the business domain, uncontaminated by technical or implementation details.

-   **Entities and Aggregate Roots**: These are the core business objects, distinguished by their identity (an `Id`). They contain both data and the business logic that operates on that data. Aggregate Roots are special entities that serve as the entry point to a cluster of related objects, enforcing consistency boundaries for transactions.
-   **Value Objects**: Immutable objects that represent descriptive aspects of the domain. They are identified by their values, not an Id (e.g., an `Address` or a `Money` object).
-   **Domain Events**: These are records of significant business events that have occurred within an aggregate. For example, `TenantCreatedEvent` or `ItemShippedEvent`. In an Event Sourcing/CQRS architecture, these events are the single source of truth and are used to build the state of an aggregate and communicate changes to other parts of the system.
-   **Enums and Constants**: Defines domain-specific enumerations and constants that are used throughout the business logic.
-   **Domain-specific Interfaces**: May contain high-level, business-oriented interfaces, but not for technical concerns. For instance, it might define marker interfaces like `IAuditEvent`.

## Design Principles

-   **The Dependency Rule**: The `Domain` layer has **zero dependencies** on any other layer in the solution. It is a standalone C# project containing only plain objects and business logic. `Application`, `Infrastructure`, and `API` all depend on `Domain`, but `Domain` depends on nothing.
-   **Persistence Ignorance**: The domain models have no knowledge of how they are persisted. There are no references to Entity Framework Core, Dapper, or any other data access technology. This ensures the business logic can evolve independently of the persistence strategy.
-   **Rich Domain Model**: The entities are "rich," meaning they contain business logic within their methods. This contrasts with an "anemic" domain model where entities are just simple data containers. By co-locating data and behavior, we ensure that business rules are always enforced and the model is always in a consistent state.

This layer is the foundation upon which the entire application is built. Its stability and independence are critical to the long-term health and maintainability of the project.