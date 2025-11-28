using System;

namespace StorIA.Core.Application.DTOs;

/// <summary>
/// Represents a Data Transfer Object for a tenant.
/// </summary>
/// <remarks>
/// This DTO provides a client-friendly representation of a tenant, which is a top-level
/// entity for data isolation in a multi-tenant architecture.
/// </remarks>
public class TenantDto
{
    /// <summary>Gets or sets the unique identifier of the tenant.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the human-readable name of the tenant.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique, URL-friendly identifier for the tenant, often used in hostnames
    /// or URL paths to route requests (e.g., "acme-corp").
    /// </summary>
    public string Identifier { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the tenant's account is active.</summary>
    public bool IsActive { get; set; }
}
