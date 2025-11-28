using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

using StorIA.Core.Infrastructure.Scripting.Core;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Provides a secure HTTP client implementation designed to prevent Server-Side Request Forgery (SSRF)
    /// attacks when executing requests on behalf of untrusted plugins or scripts.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Security Mechanisms:</b>
    /// <list type="bullet">
    /// <item><b>Allow-List Validation:</b> Enforces an explicit allow-list of domains for every request.</item>
    /// <item><b>Isolation:</b> Uses <see cref="IHttpClientFactory"/> to ensure proper socket management and DNS handling.</item>
    /// </list>
    /// </para>
    /// </remarks>
    public class SafeHttpClient : ISafeHttpClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SafeHttpClient"/>.
        /// </summary>
        /// <param name="httpClientFactory">Factory to create underlying HttpClient instances.</param>
        public SafeHttpClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Validates if the target URL's host is present in the allowed domains list.
        /// </summary>
        /// <param name="url">The absolute URL to check.</param>
        /// <param name="allowedDomains">The list of permitted hostnames.</param>
        /// <returns>True if the domain is allowed; otherwise, false.</returns>
        private bool IsDomainAllowed(string url, List<string> allowedDomains)
        {
            // Defensive check: deny-by-default if no allow-list is provided.
            if (allowedDomains == null || !allowedDomains.Any())
            {
                return false;
            }

            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                // Strict equality check on hostname.
                // Note: Does not currently support wildcard subdomains (*.example.com).
                return allowedDomains.Contains(uri.Host);
            }
            return false;
        }

        /// <summary>
        /// Performs a secure HTTP GET request.
        /// </summary>
        /// <param name="url">The target URL.</param>
        /// <param name="allowedDomains">The list of allowed domains for this specific execution context.</param>
        /// <returns>The response body as a string.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the target domain is not in the allow-list.</exception>
        /// <exception cref="HttpRequestException">Thrown if the request fails (non-success status code).</exception>
        public async Task<string> GetAsync(string url, List<string> allowedDomains)
        {
            if (!IsDomainAllowed(url, allowedDomains))
            {
                throw new InvalidOperationException($"Domain not allowed: {url}. Security policy violation.");
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        /// <summary>
        /// Performs a secure HTTP POST request.
        /// </summary>
        /// <param name="url">The target URL.</param>
        /// <param name="content">The string content to post (sent as StringContent).</param>
        /// <param name="allowedDomains">The list of allowed domains.</param>
        /// <returns>The response body as a string.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the target domain is not in the allow-list.</exception>
        /// <exception cref="HttpRequestException">Thrown if the request fails.</exception>
        public async Task<string> PostAsync(string url, string content, List<string> allowedDomains)
        {
            if (!IsDomainAllowed(url, allowedDomains))
            {
                throw new InvalidOperationException($"Domain not allowed: {url}. Security policy violation.");
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync(url, new StringContent(content));
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
