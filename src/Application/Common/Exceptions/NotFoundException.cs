using System;

namespace StorIA.Core.Application.Common.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when a specific requested entity or resource was not found.
    /// This typically corresponds to a 404 Not Found HTTP status code.
    /// </summary>
    /// <remarks>
    /// This exception should be used to indicate that a resource, which is identifiable by a key
    /// (e.g., a primary key or a unique identifier), does not exist in the data store.
    /// It is a common exception to throw from query handlers or repositories when a lookup fails.
    /// A global exception handler middleware should catch this and translate it into a standard 404 response.
    /// </remarks>
    /// <threadsafety>
    /// This exception class is thread-safe.
    /// </threadsafety>
    public class NotFoundException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotFoundException"/> class with a formatted error message.
        /// </summary>
        /// <param name="name">The name of the entity or resource that was not found (e.g., "User", "Product").</param>
        /// <param name="key">The key or identifier used to look up the entity (e.g., a GUID, an integer ID).</param>
        public NotFoundException(string name, object key)
            : base($"Entity \"{name}\" ({key}) was not found.")
        {
        }
    }
}
