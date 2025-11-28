using System;

namespace StorIA.Core.Domain.Attributes
{
    /// <summary>
    /// Specifies the schema version of a Domain Event for upcasting purposes.
    /// </summary>
    /// <remarks>
    /// Used by the event store deserializer and <c>UpcasterManager</c> to identify the version of the persisted event data.
    /// Events without this attribute are assumed to be version 1.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class EventVersionAttribute : Attribute
    {
        /// <summary>
        /// Gets the positive integer version number of the event schema.
        /// </summary>
        /// <value>
        /// An integer greater than or equal to 1.
        /// </value>
        public int Version { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="EventVersionAttribute"/> class.
        /// </summary>
        /// <param name="version">
        /// The version number. Must be a positive integer (>= 1).
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="version"/> is less than 1.
        /// </exception>
        public EventVersionAttribute(int version)
        {
            if (version < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(version), "Version must be a positive integer.");
            }
            Version = version;
        }
    }
}
