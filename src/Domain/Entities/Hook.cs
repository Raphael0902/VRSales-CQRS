using System;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a binding between a lifecycle hook point and a script.
    /// </summary>
    /// <remarks>
    /// Allows injecting custom logic at specific points in the application flow (e.g., "before:CreateItem").
    /// </remarks>
    public class Hook
    {
        /// <summary>
        /// Unique identifier of the hook binding.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// The name of the hook point (e.g., "after:InvoicePaid").
        /// </summary>
        public string HookName { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key referencing the script to execute.
        /// </summary>
        public Guid ScriptId { get; set; }

        /// <summary>
        /// Timestamp of creation.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
