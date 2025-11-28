using System;
using MediatR;
using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Features.Tenants.Queries;

/// <summary>
/// Represents a query to retrieve a single tenant by its unique identifier.
/// </summary>
/// <remarks>
/// The handler for this query will find the tenant with the specified ID and return
/// it as a <see cref="TenantDto"/>. If no tenant is found, it will return null.
/// </remarks>
public class GetTenantByIdQuery : IRequest<TenantDto?>
{
    /// <summary>
    /// Gets or sets the unique identifier of the tenant to retrieve.
    /// </summary>
    public Guid Id { get; set; }
}
