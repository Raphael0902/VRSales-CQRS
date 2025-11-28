using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Monitoring;
using StorIA.Core.Infrastructure.Scripting.Core;

namespace StorIA.Core.Application.Services
{
    public class DomainHookService : IDomainHookService
    {
        private readonly IPluginPackageManager _pluginPackageManager;
        private readonly IScriptingFactory _scriptingFactory;
        private readonly ILogger<DomainHookService> _logger;
        private readonly IAppMetrics _appMetrics;

        public DomainHookService(
            IPluginPackageManager pluginPackageManager,
            IScriptingFactory scriptingFactory,
            ILogger<DomainHookService> logger,
            IAppMetrics appMetrics)
        {
            _pluginPackageManager = pluginPackageManager;
            _scriptingFactory = scriptingFactory;
            _logger = logger;
            _appMetrics = appMetrics;
        }

        public async Task<object> TriggerHookAsync(string hookName, object context)
        {
            var modifiedContext = context;

            // Find active, script-based plugins that are registered for this hook
            var relevantPlugins = _pluginPackageManager.DiscoveredPlugins
                .Where(p => p.IsActive &&
                            p.Manifest.Type == "Script" &&
                            (p.Manifest.Hooks.Commands.Contains(hookName) || p.Manifest.Hooks.Events.Contains(hookName)));

            foreach (var plugin in relevantPlugins)
            {
                var scriptPath = Path.Combine(plugin.PackagePath, plugin.Manifest.Main);
                if (!File.Exists(scriptPath))
                {
                    _logger.LogError("Script file not found for plugin {PluginId} at path {ScriptPath}", plugin.Manifest.Id, scriptPath);
                    continue;
                }

                var engineName = plugin.Manifest.Engine?.ToString() ?? "Unknown";
                var scriptContent = await File.ReadAllTextAsync(scriptPath);
                var stopwatch = Stopwatch.StartNew();
                string status = "error";

                try
                {
                    // Fail-fast: A script-based plugin MUST define its engine.
                    if (!plugin.Manifest.Engine.HasValue)
                    {
                        _logger.LogError("Plugin {PluginId} is of type 'Script' but is missing the 'engine' property in its manifest. Skipping execution.", plugin.Manifest.Id);
                        continue;
                    }

                    // Get an engine instance that is pre-configured with the secure SDK proxy for this specific plugin
                    var engine = _scriptingFactory.GetEngine(plugin.Manifest.Engine.Value, plugin.Manifest);

                    var result = await engine.ExecuteAsync(scriptContent, new System.Collections.Generic.Dictionary<string, object> { { "context", modifiedContext } }, new CancellationTokenSource(TimeSpan.FromSeconds(10)).Token);

                    if (result.Succeeded)
                    {
                        status = "success";
                        if (result.ReturnValue != null)
                        {
                            modifiedContext = result.ReturnValue;
                        }
                    }
                    else
                    {
                        _logger.LogError("Error executing script for plugin {PluginId} on hook {HookName}: {ErrorMessage}", plugin.Manifest.Id, hookName, result.ErrorMessage);
                        if (hookName.StartsWith("before:"))
                        {
                            throw new Exception($"Script for plugin {plugin.Manifest.Id} failed for hook {hookName}: {result.ErrorMessage}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An unexpected error occurred while executing script for plugin {PluginId}", plugin.Manifest.Id);
                    if (hookName.StartsWith("before:"))
                    {
                        throw;
                    }
                }
                finally
                {
                    stopwatch.Stop();
                    _appMetrics.RecordScriptExecutionTime(engineName, hookName, stopwatch.ElapsedMilliseconds);
                    _appMetrics.IncrementScriptExecution(engineName, hookName, status);
                }
            }

            return modifiedContext;
        }
    }
}
