using System.Security.Claims;

using StorIA.Core.Domain.Events;

namespace StorIA.Core.Application.DTOs.Audit
{
    /// <summary>
    /// Represents a Data Transfer Object (DTO) that encapsulates a domain event and the
    /// security principal associated with the context in which the event was raised.
    /// </summary>
    /// <remarks>
    /// This DTO is a transient object used within the application's audit pipeline.
    /// It pairs an <see cref="IDomainEvent"/> with the <see cref="ClaimsPrincipal"/> of the user
    /// who triggered the action. This allows for the enrichment of audit logs with crucial
    /// user context before they are persisted.
    /// </remarks>
    public class AuditEvent
    {
        /// <summary>
        /// Gets or sets the domain event that occurred.
        /// </summary>
        public IDomainEvent DomainEvent { get; set; }

        /// <summary>
        /// Gets or sets the security principal of the user who initiated the action that
        /// resulted in the domain event. Can be null if the event was triggered by a system process.
        /// </summary>
        public ClaimsPrincipal? Principal { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditEvent"/> class.
        /// </summary>
        /// <param name="domainEvent">The domain event that occurred.</param>
        /// <param name="principal">The associated security principal. This is an optional parameter.</param>
        public AuditEvent(IDomainEvent domainEvent, ClaimsPrincipal? principal = null)
        {
            DomainEvent = domainEvent;
            Principal = principal;
        }
    }
}
