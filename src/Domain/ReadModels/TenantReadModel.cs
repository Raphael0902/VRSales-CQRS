using System;

namespace StorIA.Core.Domain.ReadModels;

/// <summary>
/// A denormalized read model for tenant information.
/// </summary>
/// <remarks>
/// Used for tenant resolution and listing. Updated via <c>TenantCreatedEvent</c> and other tenant lifecycle events.
/// </remarks>
public class TenantReadModel
{
    /// <summary>
    /// Gets or sets the unique identifier of the tenant.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of the tenant.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique string identifier for the tenant (e.g., subdomain).
    /// </summary>
    public string Identifier { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the tenant is active and can access the system.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when the tenant was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
