using System;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a user-defined script for extending application logic.
    /// </summary>
    public class Script
    {
        /// <summary>
        /// Unique identifier of the script.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Identifier of the tenant owning the script.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Friendly name of the script.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The source code of the script.
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// The programming language used (e.g., JavaScript, Python).
        /// </summary>
        public ScriptLanguage Language { get; set; }

        /// <summary>
        /// Version number for change tracking.
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// Timestamp of creation.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
