using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Authentication;
using System.Text.Json;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Domain.Entities.Plugins;

namespace StorIA.Core.Infrastructure.Scripting.Core.Proxies
{
    /// <summary>
    /// Acts as a secure gateway (facade) between sandboxed scripts and the core application.
    /// Intercepts and validates all calls from plugins, enforcing permissions defined in the <see cref="PluginManifest"/>.
    /// </summary>
    /// <remarks>
    /// This proxy is exposed to the scripting environment as the global 'storia' object.
    /// It provides a simplified API for dispatching commands, queries, and performing HTTP requests,
    /// while strictly enforcing the permission model (whitelist) for each action.
    /// </remarks>
    public class SecureSdkProxy
    {
        private readonly IMediator _mediator;
        private readonly ISafeHttpClient _httpClient;
        private readonly ILogger _logger;
        private readonly PluginManifest _manifest;

        // CACHE STRATEGY:
        // We use a static dictionary to cache the mapping between request names (string) and their System.Type.
        // This avoids expensive reflection scans on every request.
        // Thread-safety is managed via a double-checked locking pattern during initialization.
        private static readonly Dictionary<string, Type> _mediatorRequestTypes = new();
        private static bool _typesLoaded = false;
        private static readonly object _typeLoadLock = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="SecureSdkProxy"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance for dispatching requests.</param>
        /// <param name="httpClient">The safe HTTP client for network egress.</param>
        /// <param name="logger">The logger instance.</param>
        /// <param name="manifest">The plugin manifest containing the security context.</param>
        public SecureSdkProxy(IMediator mediator, ISafeHttpClient httpClient, ILogger logger, PluginManifest manifest)
        {
            _mediator = mediator;
            _httpClient = httpClient;
            _logger = logger;
            _manifest = manifest;
            EnsureMediatorTypesAreLoaded();
        }

        // LAZY INITIALIZATION:
        // Scans the application assemblies for MediatR requests only once per application lifetime.
        // This setup is critical for performance in a high-throughput environment.
        private void EnsureMediatorTypesAreLoaded()
        {
            lock (_typeLoadLock)
            {
                if (_typesLoaded) return;

                // ASSEMBLY SCANNING:
                // We target specific core assemblies to limit the scope and improve startup time.
                var assemblies = new[]
                {
                    Assembly.Load("StorIA-Lite.Application"),
                    Assembly.Load("StorIA-Lite.Infrastructure")
                };

                var requestTypes = assemblies
                    .SelectMany(a => a.GetTypes())
                    .Where(t => t is { IsAbstract: false, IsInterface: false } &&
                                t.GetInterfaces().Contains(typeof(IBaseRequest)))
                    .ToList();

                foreach (var type in requestTypes)
                {
                    // Indexing by Name assumes no collisions across namespaces, which is a constraint we accept for simplicity here.
                    // Ideally, plugins should use fully qualified names if collisions become an issue.
                    _mediatorRequestTypes[type.Name] = type;
                }

                _typesLoaded = true;
            }
        }

        // CORE DISPATCH LOGIC:
        // Centralizes permission checking, type resolution, and payload deserialization.
        private async Task<object?> SendRequestAsync(string requestName, object payload, IReadOnlyList<string> permissions)
        {
            // SECURITY CHECK:
            // Explicitly verify if the requested command/query is present in the plugin's allowed list.
            if (!permissions.Contains(requestName))
            {
                var errorMessage = $"Plugin '{_manifest.Id}' does not have permission to execute '{requestName}'.";
                _logger.LogWarning(errorMessage);
                throw new AuthenticationException(errorMessage);
            }

            // TYPE RESOLUTION:
            // Look up the C# type from the cache.
            if (!_mediatorRequestTypes.TryGetValue(requestName, out var requestType))
            {
                var errorMessage = $"MediatR request '{requestName}' not found or is not a valid request type.";
                _logger.LogError(errorMessage);
                throw new InvalidOperationException(errorMessage);
            }

            try
            {
                // INTEROP MARSHALING:
                // The payload comes from the script engine (e.g., Jint.Native.ObjectInstance).
                // We serialize it to JSON and then deserialize it back to the specific C# DTO type.
                // This is robust against engine-specific types and handles nested object structures well.
                var jsonPayload = JsonSerializer.Serialize(payload);
                var requestObject = JsonSerializer.Deserialize(jsonPayload, requestType, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (requestObject == null)
                {
                    throw new InvalidOperationException($"Failed to deserialize payload for request '{requestName}'.");
                }

                return await _mediator.Send(requestObject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error dispatching MediatR request '{RequestName}' for plugin '{PluginId}'.", requestName, _manifest.Id);
                throw; // Propagate the exception to the script engine to handle or fail.
            }
        }

        /// <summary>
        /// Dispatches a command (write operation) to the core application system.
        /// </summary>
        /// <param name="commandName">
        /// The name of the command to execute (e.g., "CreateUserCommand").
        /// Must match the C# class name exactly.
        /// </param>
        /// <param name="payload">
        /// The command parameters as a script object (dictionary/JSON-like).
        /// </param>
        /// <returns>
        /// A task containing the result of the command execution, or null if void.
        /// </returns>
        /// <exception cref="AuthenticationException">
        /// Thrown if the plugin manifest does not explicitly allow this command.
        /// </exception>
        public async Task<object?> dispatch(string commandName, object payload)
        {
            return await SendRequestAsync(commandName, payload, _manifest.Permissions.Commands);
        }

        /// <summary>
        /// Executes a query (read operation) against the core application system.
        /// </summary>
        /// <param name="queryName">
        /// The name of the query to execute (e.g., "GetUserByIdQuery").
        /// Must match the C# class name exactly.
        /// </param>
        /// <param name="payload">
        /// The query parameters as a script object.
        /// </param>
        /// <returns>
        /// A task containing the query result data.
        /// </returns>
        /// <exception cref="AuthenticationException">
        /// Thrown if the plugin manifest does not explicitly allow this query.
        /// </exception>
        public async Task<object?> execute(string queryName, object payload)
        {
            return await SendRequestAsync(queryName, payload, _manifest.Permissions.Queries);
        }

        /// <summary>
        /// Performs an HTTP GET request to an external resource.
        /// </summary>
        /// <param name="url">The absolute URL to retrieve.</param>
        /// <returns>The response body as a string.</returns>
        /// <exception cref="AuthenticationException">If the domain is not in the allowed egress list.</exception>
        public async Task<string> get(string url)
        {
            return await _httpClient.GetAsync(url, _manifest.Permissions.Egress);
        }

        /// <summary>
        /// Performs an HTTP POST request to an external resource.
        /// </summary>
        /// <param name="url">The absolute URL to post to.</param>
        /// <param name="data">The string content to post.</param>
        /// <returns>The response body as a string.</returns>
        /// <exception cref="AuthenticationException">If the domain is not in the allowed egress list.</exception>
        public async Task<string> post(string url, string data)
        {
            return await _httpClient.PostAsync(url, data, _manifest.Permissions.Egress);
        }

        /// <summary>
        /// Logs an informational message from the plugin.
        /// </summary>
        /// <param name="message">The message content.</param>
        public void info(string message)
        {
            _logger.LogInformation("Plugin '{PluginId}': {Message}", _manifest.Id, message);
        }
    }
}
