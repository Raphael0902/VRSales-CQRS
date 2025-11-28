using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.DTOs.Plugins;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Core.API.Controllers
{
    /// <summary>
    /// Controller for managing the plugin ecosystem.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Handles discovery, inspection, activation, and deactivation of plugins.
    /// </para>
    /// </remarks>
    [ApiController]
    [Route("api/v1/plugins")]
    public class PluginsController : ControllerBase
    {
        private readonly IPluginPackageManager _pluginPackageManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="PluginsController"/> class.
        /// </summary>
        /// <param name="pluginPackageManager">The plugin manager service.</param>
        public PluginsController(IPluginPackageManager pluginPackageManager)
        {
            _pluginPackageManager = pluginPackageManager;
        }

        /// <summary>
        /// Lists all discovered plugins available in the system.
        /// </summary>
        /// <returns>A collection of plugin metadata.</returns>
        [HttpGet]
        public IActionResult GetDiscoveredPlugins()
        {
            var plugins = _pluginPackageManager.DiscoveredPlugins.Select(p => new
            {
                Id = p.Manifest.Id,
                Version = p.Manifest.Version,
                Type = p.Manifest.Type,
                IsActive = p.IsActive
            });
            return Ok(plugins);
        }

        /// <summary>
        /// Retrieves detailed information about a specific plugin.
        /// </summary>
        /// <param name="pluginId">The unique ID of the plugin (case-insensitive).</param>
        /// <returns>The plugin details including manifest.</returns>
        [HttpGet("{pluginId}")]
        public IActionResult GetPluginById(string pluginId)
        {
            var plugin = _pluginPackageManager.DiscoveredPlugins.FirstOrDefault(p => p.Manifest.Id.Equals(pluginId, StringComparison.OrdinalIgnoreCase));
            if (plugin == null)
            {
                return NotFound();
            }

            var dto = new
            {
                Id = plugin.Manifest.Id,
                Version = plugin.Manifest.Version,
                Type = plugin.Manifest.Type,
                IsActive = plugin.IsActive,
                Manifest = plugin.Manifest
            };
            return Ok(dto);
        }

        /// <summary>
        /// Gets the list of permissions requested by a plugin.
        /// </summary>
        /// <param name="pluginId">The plugin ID.</param>
        /// <returns>A list of permission strings.</returns>
        [HttpGet("{pluginId}/permissions")]
        public IActionResult GetPluginPermissions(string pluginId)
        {
            var plugin = _pluginPackageManager.DiscoveredPlugins.FirstOrDefault(p => p.Manifest.Id.Equals(pluginId, StringComparison.OrdinalIgnoreCase));
            if (plugin == null)
            {
                return NotFound();
            }

            return Ok(plugin.Manifest.Permissions);
        }

        /// <summary>
        /// Activates a plugin, enabling its functionality.
        /// </summary>
        /// <param name="pluginId">The plugin ID.</param>
        /// <returns>OK if successful.</returns>
        [HttpPost("{pluginId}/activate")]
        public async Task<IActionResult> ActivatePlugin(string pluginId)
        {
            try
            {
                await _pluginPackageManager.ActivatePluginAsync(pluginId);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Deactivates a plugin, disabling its functionality.
        /// </summary>
        /// <param name="pluginId">The plugin ID.</param>
        /// <returns>OK if successful.</returns>
        [HttpPost("{pluginId}/deactivate")]
        public async Task<IActionResult> DeactivatePlugin(string pluginId)
        {
            try
            {
                await _pluginPackageManager.DeactivatePluginAsync(pluginId);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
