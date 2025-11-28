using System;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Events.Financials
{
    /// <summary>
    /// Event raised when a new financial account is created in the Chart of Accounts.
    /// </summary>
    /// <param name="AggregateId">The unique identifier of the new account.</param>
    /// <param name="TenantId">The tenant identifier.</param>
    /// <param name="Name">The name of the account.</param>
    /// <param name="Code">The account code (e.g., "1.1.01").</param>
    /// <param name="Type">The classification type (Asset, Liability, etc.).</param>
    /// <param name="ParentAccountId">The identifier of the parent account, if any.</param>
    /// <param name="IsActive">Whether the account is initially active.</param>
    public record AccountCreated(
        Guid AggregateId,
        Guid TenantId,
        string Name,
        string Code,
        AccountType Type,
        Guid? ParentAccountId,
        bool IsActive
    ) : DomainEventBase(AggregateId);
}
