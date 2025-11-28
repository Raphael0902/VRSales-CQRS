using System;
using System.Collections.Generic;
using System.Linq;

using MediatR;

using Microsoft.Extensions.Logging;

using StorIA.Core.Domain.Entities.Plugins;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Infrastructure.Scripting.Core.Proxies;

namespace StorIA.Core.Infrastructure.Scripting.Core
{
    /// <summary>
    /// The default implementation of <see cref="IScriptingFactory"/>.
    /// Manages the registration and instantiation of supported scripting engines.
    /// </summary>
    /// <remarks>
    /// This factory uses a prototype pattern where engine implementations are registered as singletons or transients,
    /// but their types are cached to allow creating fresh, isolated instances for each request.
    /// It also handles the complex dependency injection required to bootstrap the <see cref="SecureSdkProxy"/>.
    /// </remarks>
    public class ScriptingFactory : IScriptingFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IReadOnlyDictionary<ScriptLanguage, Type> _engineTypes;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptingFactory"/> class.
        /// </summary>
        /// <param name="serviceProvider">
        /// The service provider used to resolve dependencies for engine instances and proxies.
        /// </param>
        /// <param name="engines">
        /// An enumerable of registered scripting engine implementations. These are used to discover
        /// the concrete types associated with each <see cref="ScriptLanguage"/>.
        /// </param>
        public ScriptingFactory(IServiceProvider serviceProvider, IEnumerable<IScriptingEngine> engines)
        {
            _serviceProvider = serviceProvider;
            // STRATEGY: Store types, not instances.
            // We need a fresh instance of the engine for every request to ensure
            // that the global state (variables, context) is isolated per execution.
            _engineTypes = engines.ToDictionary(e => e.Language, e => e.GetType());
        }

        /// <summary>
        /// Creates a new scripting engine instance configured with a secure proxy for the specified plugin.
        /// </summary>
        /// <param name="language">The target script language.</param>
        /// <param name="manifest">The plugin manifest defining permissions and identity.</param>
        /// <returns>An initialized <see cref="IScriptingEngine"/> with the 'storia' global object injected.</returns>
        /// <exception cref="NotSupportedException">If the language is not supported.</exception>
        /// <exception cref="InvalidOperationException">If required dependencies (Mediator, HttpClient, Logger) cannot be resolved.</exception>
        public IScriptingEngine GetEngine(ScriptLanguage language, PluginManifest manifest)
        {
            if (!_engineTypes.TryGetValue(language, out var engineType))
            {
                throw new NotSupportedException($"Script language '{language}' is not supported.");
            }

            // DEPENDENCY RESOLUTION:
            // Manually resolve dependencies from the root provider. This is necessary because
            // we are creating the SecureSdkProxy manually, which requires specific instances
            // that might be scoped or transient.
            var mediator = _serviceProvider.GetService(typeof(IMediator)) as IMediator
                           ?? throw new InvalidOperationException("IMediator is not registered in the service provider.");
            var httpClient = _serviceProvider.GetService(typeof(ISafeHttpClient)) as ISafeHttpClient
                             ?? throw new InvalidOperationException("ISafeHttpClient is not registered in the service provider.");
            var loggerFactory = _serviceProvider.GetService(typeof(ILoggerFactory)) as ILoggerFactory
                                ?? throw new InvalidOperationException("ILoggerFactory is not registered in the service provider.");

            // Create a dedicated logger for this specific plugin to enable granular filtering.
            var logger = loggerFactory.CreateLogger($"Plugin.{manifest.Id}");

            // PROXY CONSTRUCTION:
            // The SecureSdkProxy acts as the gatekeeper. It must be instantiated with the specific
            // manifest for this plugin to enforce the correct permissions.
            var proxy = new SecureSdkProxy(mediator, httpClient, logger, manifest);

            // ENGINE INSTANTIATION:
            // Use Activator to create a fresh instance of the engine.
            // Assumption: Engine implementations must have a parameterless constructor or be compatible with this activation.
            var engine = Activator.CreateInstance(engineType) as IScriptingEngine
                         ?? throw new InvalidOperationException($"Could not create an instance of the scripting engine for '{language}'.");

            // INJECTION:
            // Expose the proxy as the global 'storia' object in the script environment.
            engine.SetGlobal("storia", proxy);

            return engine;
        }

        /// <summary>
        /// Creates a raw scripting engine instance without a secure proxy.
        /// </summary>
        /// <param name="language">The target script language.</param>
        /// <returns>An initialized <see cref="IScriptingEngine"/>.</returns>
        /// <exception cref="NotSupportedException">If the language is not supported.</exception>
        public IScriptingEngine GetEngine(ScriptLanguage language)
        {
            if (!_engineTypes.TryGetValue(language, out var engineType))
            {
                throw new NotSupportedException($"Script language '{language}' is not supported.");
            }
            // Compatibility mode: No proxy is injected.
            return (Activator.CreateInstance(engineType) as IScriptingEngine)
                   ?? throw new InvalidOperationException($"Could not create an instance of the scripting engine for '{language}'.");
        }
    }
}
