using System.Collections.Generic;

using MediatR;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Audit.Queries
{
    /// <summary>
    /// Represents a query to retrieve a paginated list of audit logs.
    /// </summary>
    /// <remarks>
    /// This CQRS query encapsulates the parameters for fetching audit logs. The corresponding
    /// handler will process these parameters, query the underlying audit data store (e.g., Elasticsearch),
    /// and return a collection of <see cref="AuditLog"/> entities.
    /// </remarks>
    public class GetAuditEventsQuery : IRequest<IEnumerable<AuditLog>>
    {
        /// <summary>
        /// Gets or sets the page number to retrieve. Defaults to 1.
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets or sets the number of items per page. Defaults to 100.
        /// </summary>
        public int PageSize { get; set; } = 100;

        /// <summary>
        /// Gets or sets an optional filter to retrieve logs of a specific event type.
        /// </summary>
        public string EventType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets an optional filter to retrieve logs initiated by a specific user ID.
        /// </summary>
        public string UserId { get; set; } = string.Empty;
    }
}
