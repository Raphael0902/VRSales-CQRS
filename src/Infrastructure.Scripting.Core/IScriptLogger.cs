namespace StorIA.Core.Infrastructure.Scripting.Core
{
    /// <summary>
    /// Defines a contract for logging within a script execution context.
    /// Acts as a bridge between the sandboxed script environment and the host's logging infrastructure.
    /// </summary>
    /// <remarks>
    /// Implementations of this interface are typically exposed to scripts (e.g., via a global 'log' object)
    /// to allow them to emit diagnostic information. The logs are captured and associated with the
    /// specific script execution session.
    /// </remarks>
    public interface IScriptLogger
    {
        /// <summary>
        /// Logs an informational message.
        /// </summary>
        /// <param name="message">
        /// The message to log. Should not be null.
        /// </param>
        void Info(string message);

        /// <summary>
        /// Logs a warning message.
        /// </summary>
        /// <param name="message">
        /// The message to log. Should not be null.
        /// </param>
        void Warn(string message);

        /// <summary>
        /// Logs an error message.
        /// </summary>
        /// <param name="message">
        /// The message to log. Should not be null.
        /// </param>
        void Error(string message);
    }
}
