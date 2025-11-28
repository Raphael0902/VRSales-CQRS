using System.Collections.Generic;
using System.Threading.Tasks;

namespace StorIA.Core.Infrastructure.Scripting.Core
{
    /// <summary>
    /// Defines a contract for a secure, restricted HTTP client wrapper designed for use within sandboxed scripts.
    /// Enforces explicit egress policies to prevent unauthorized network access.
    /// </summary>
    /// <remarks>
    /// This interface is intended to be implemented by a proxy that validates the target URL against an allowed list
    /// of domains before attempting any network connection. This is a critical security control for the plugin system.
    /// </remarks>
    public interface ISafeHttpClient
    {
        /// <summary>
        /// Performs an asynchronous HTTP GET request to the specified URL, enforcing allowed domain restrictions.
        /// </summary>
        /// <param name="url">
        /// The absolute URL to retrieve. Must be a well-formed HTTP/HTTPS URI.
        /// </param>
        /// <param name="allowedDomains">
        /// A list of allowed domain patterns (e.g., "example.com", "*.api.org").
        /// The request will be rejected if the URL's host does not match any pattern in this list.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the response body as a string.
        /// </returns>
        /// <exception cref="System.Security.Authentication.AuthenticationException">
        /// Thrown if the URL's domain is not in the <paramref name="allowedDomains"/> list.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// Thrown if the <paramref name="url"/> is invalid or malformed.
        /// </exception>
        Task<string> GetAsync(string url, List<string> allowedDomains);

        /// <summary>
        /// Performs an asynchronous HTTP POST request to the specified URL with the given content, enforcing allowed domain restrictions.
        /// </summary>
        /// <param name="url">
        /// The absolute URL to post to. Must be a well-formed HTTP/HTTPS URI.
        /// </param>
        /// <param name="content">
        /// The string content to include in the body of the POST request.
        /// </param>
        /// <param name="allowedDomains">
        /// A list of allowed domain patterns (e.g., "example.com", "*.api.org").
        /// The request will be rejected if the URL's host does not match any pattern in this list.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the response body as a string.
        /// </returns>
        /// <exception cref="System.Security.Authentication.AuthenticationException">
        /// Thrown if the URL's domain is not in the <paramref name="allowedDomains"/> list.
        /// </exception>
        /// <exception cref="System.ArgumentException">
        /// Thrown if the <paramref name="url"/> is invalid or malformed.
        /// </exception>
        Task<string> PostAsync(string url, string content, List<string> allowedDomains);
    }
}
