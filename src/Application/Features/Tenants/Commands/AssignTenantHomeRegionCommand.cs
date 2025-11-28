using System;

using MediatR;

namespace StorIA.Core.Application.Features.Tenants.Commands
{
    /// <summary>
    /// Represents a command to assign or update the home region for a specific tenant.
    /// </summary>
    /// <remarks>
    /// In a geo-distributed system, the home region is a critical piece of metadata that dictates
    /// where a tenant's data should primarily reside. This command is used by administrative
    /// processes to set this value, ensuring data residency and locality requirements are met.
    /// </remarks>
    public class AssignTenantHomeRegionCommand : IRequest
    {
        /// <summary>
        /// Gets or sets the unique identifier of the tenant to be updated.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the home region to assign (e.g., "us-east-1", "eu-central-1").
        /// </summary>
        public string HomeRegion { get; set; } = string.Empty;
    }
}
