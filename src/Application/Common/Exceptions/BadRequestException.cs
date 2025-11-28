using System;

namespace StorIA.Core.Application.Common.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when a client's request is malformed, invalid,
    /// or cannot be processed by the server. This typically corresponds to a 400 Bad Request HTTP status code.
    /// </summary>
    /// <remarks>
    /// This exception should be used in the application layer (e.g., in command handlers)
    /// to signal that a request failed due to invalid input that should have been caught
    /// by client-side validation but was not. It indicates a client error, not a server failure.
    /// A global exception handler middleware should catch this exception and translate it into
    /// a standardized HTTP 400 response.
    /// </remarks>
    /// <threadsafety>
    /// This exception class is thread-safe.
    /// </threadsafety>
    public class BadRequestException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BadRequestException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">
        /// The error message that explains the reason for the exception.
        /// This message should be clear and concise, as it may be propagated to the client.
        /// </param>
        public BadRequestException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BadRequestException"/> class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">
        /// The exception that is the cause of the current exception, or a null reference
        /// if no inner exception is specified.
        /// </param>
        public BadRequestException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
