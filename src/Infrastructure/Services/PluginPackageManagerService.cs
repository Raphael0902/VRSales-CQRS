using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Authentication;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.DTOs.Plugins;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Plugins;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Manages the lifecycle of extension plugins, including discovery, installation, validation, activation, and deactivation.
    /// Runs as a hosted service to initialize plugins at application startup.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Architecture:</b>
    /// The manager scans a local 'plugins' directory for ZIP archives. Each archive must contain a `plugin.json` manifest
    /// and a `plugin.sig` digital signature.
    /// </para>
    /// <para>
    /// <b>Security:</b>
    /// Strict signature verification is enforced. Unsigned or invalidly signed plugins are rejected to prevent
    /// code injection or tampering.
    /// </para>
    /// </remarks>
    public class PluginPackageManagerService : IHostedService, IPluginPackageManager
    {
        private readonly ILogger<PluginPackageManagerService> _logger;
        private readonly ISigningService _signingService;
        private readonly List<PluginPackage> _discoveredPlugins = new();
        private readonly Dictionary<string, PluginPackage> _activePlugins = new();

        // Hardcoded convention for plugin storage relative to the binary.
        private readonly string _pluginsDir = Path.Combine(AppContext.BaseDirectory, "plugins");

        /// <summary>
        /// Initializes a new instance of the <see cref="PluginPackageManagerService"/>.
        /// </summary>
        /// <param name="logger">Diagnostic logger.</param>
        /// <param name="signingService">Cryptographic service for signature verification.</param>
        public PluginPackageManagerService(ILogger<PluginPackageManagerService> logger, ISigningService signingService)
        {
            _logger = logger;
            _signingService = signingService;
        }

        /// <summary>
        /// Gets the collection of all valid plugins found in the repository, regardless of their active state.
        /// </summary>
        public IEnumerable<PluginPackage> DiscoveredPlugins => _discoveredPlugins;

        /// <summary>
        /// Scans the plugins directory and installs any found packages on startup.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token for the start process.</param>
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Plugin Package Manager starting...");
            if (!Directory.Exists(_pluginsDir))
            {
                _logger.LogWarning("Plugins directory not found at '{PluginsDir}'. Creating it...", _pluginsDir);
                Directory.CreateDirectory(_pluginsDir);
                return Task.CompletedTask;
            }

            var pluginArchives = Directory.GetFiles(_pluginsDir, "*.zip");
            foreach (var pluginArchivePath in pluginArchives)
            {
                try
                {
                    InstallPluginFromArchive(pluginArchivePath);
                }
                catch (Exception ex)
                {
                    // Fail-safe: A broken plugin should not crash the host application.
                    _logger.LogError(ex, "Failed to load plugin package: {PluginPath}", pluginArchivePath);
                }
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// Gracefully deactivates all plugins on shutdown.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token for the stop process.</param>
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Plugin Package Manager stopping...");
            var activePluginIds = _activePlugins.Keys.ToList();
            foreach (var pluginId in activePluginIds)
            {
                // Synchronous wait is acceptable here as part of graceful shutdown
                DeactivatePluginAsync(pluginId).GetAwaiter().GetResult();
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// Installs a plugin from a local file path.
        /// </summary>
        /// <param name="packagePath">The full path to the .zip package.</param>
        /// <exception cref="AuthenticationException">Thrown if signature verification fails.</exception>
        /// <exception cref="InvalidDataException">Thrown if the package structure is invalid.</exception>
        public Task InstallPluginAsync(string packagePath)
        {
            try
            {
                InstallPluginFromArchive(packagePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to install plugin package: {PluginPath}", packagePath);
                throw;
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// Marks a discovered plugin as active.
        /// </summary>
        /// <param name="pluginId">The ID of the plugin to activate.</param>
        /// <exception cref="InvalidOperationException">Thrown if the plugin ID is unknown.</exception>
        public Task ActivatePluginAsync(string pluginId)
        {
            if (_activePlugins.ContainsKey(pluginId))
            {
                _logger.LogInformation("Plugin '{PluginId}' is already active.", pluginId);
                return Task.CompletedTask;
            }

            var plugin = _discoveredPlugins.FirstOrDefault(p => p.Manifest.Id == pluginId);
            if (plugin == null)
            {
                throw new InvalidOperationException($"Plugin '{pluginId}' not found.");
            }

            if (plugin.Manifest.Type == "Native")
            {
                // TODO: Implement assembly loading for Native plugins (AssemblyLoadContext).
                _logger.LogWarning("Activation for 'Native' plugins is not yet implemented.");
            }

            plugin.IsActive = true;
            _activePlugins[pluginId] = plugin;
            _logger.LogInformation("Plugin '{PluginId}' activated.", pluginId);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Deactivates a running plugin.
        /// </summary>
        /// <param name="pluginId">The ID of the plugin.</param>
        public Task DeactivatePluginAsync(string pluginId)
        {
            if (!_activePlugins.TryGetValue(pluginId, out var plugin))
            {
                _logger.LogInformation("Plugin '{PluginId}' is not active.", pluginId);
                return Task.CompletedTask;
            }

            plugin.IsActive = false;
            _activePlugins.Remove(pluginId);
            _logger.LogInformation("Plugin '{PluginId}' deactivated.", pluginId);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Internal logic to extract, verify, and register a plugin package.
        /// </summary>
        /// <param name="packagePath">Path to the archive.</param>
        private void InstallPluginFromArchive(string packagePath)
        {
            var pluginId = Path.GetFileNameWithoutExtension(packagePath);

            // Idempotency check
            if (_discoveredPlugins.Any(p => p.Manifest.Id == pluginId))
            {
                _logger.LogInformation("Plugin '{PluginId}' is already discovered.", pluginId);
                return;
            }

            var extractionPath = Path.Combine(_pluginsDir, pluginId);
            if (Directory.Exists(extractionPath))
            {
                // Clean install: remove old version artifacts
                Directory.Delete(extractionPath, true);
            }
            ZipFile.ExtractToDirectory(packagePath, extractionPath);

            var manifestPath = Path.Combine(extractionPath, "plugin.json");
            var signaturePath = Path.Combine(extractionPath, "plugin.sig");

            if (!File.Exists(manifestPath))
            {
                throw new FileNotFoundException("Manifest 'plugin.json' not found in package.", manifestPath);
            }
            if (!File.Exists(signaturePath))
            {
                throw new FileNotFoundException("Signature 'plugin.sig' not found in package. Unsigned plugins are not allowed.", signaturePath);
            }

            var manifestContent = File.ReadAllText(manifestPath);
            var signatureContent = File.ReadAllText(signaturePath);

            // CRITICAL SECURITY CHECK
            if (!_signingService.VerifySignatureAsync(manifestContent, signatureContent).GetAwaiter().GetResult())
            {
                // Abort installation immediately. Do not proceed with untrusted code.
                throw new AuthenticationException($"Plugin '{pluginId}' has an invalid signature. Installation aborted.");
            }
            _logger.LogInformation("Plugin '{PluginId}' signature verified.", pluginId);

            var manifest = JsonSerializer.Deserialize<PluginManifest>(manifestContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (manifest == null || manifest.Id != pluginId)
            {
                throw new InvalidDataException($"Plugin ID in manifest ('{manifest?.Id}') does not match package name ('{pluginId}').");
            }

            var pluginPackage = new PluginPackage(manifest, extractionPath);
            _discoveredPlugins.Add(pluginPackage);
            _logger.LogInformation("Discovered plugin: {PluginId} version {Version}", manifest.Id, manifest.Version);
        }
    }
}
