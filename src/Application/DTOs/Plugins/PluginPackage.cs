using StorIA.Core.Domain.Entities.Plugins;

namespace StorIA.Core.Application.DTOs.Plugins
{
    /// <summary>
    /// Represents a loaded plugin package, containing its manifest and runtime state.
    /// </summary>
    /// <remarks>
    /// This class is a central DTO for the plugin management system. It encapsulates a plugin's
    /// metadata (<see cref="PluginManifest"/>), its physical location on disk (<see cref="PackagePath"/>),
    /// and its current operational status (<see cref="IsActive"/>). The <c>PluginPackageManager</c>
    /// creates and manages instances of this class as it discovers and loads plugins from the filesystem.
    /// </remarks>
    public class PluginPackage
    {
        /// <summary>
        /// Gets or sets the plugin's manifest, which contains all its metadata like name, version, and capabilities.
        /// </summary>
        public PluginManifest Manifest { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the plugin is currently active and loaded.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the file system path to the root of the plugin package.
        /// </summary>
        public string PackagePath { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PluginPackage"/> class.
        /// </summary>
        /// <param name="manifest">The plugin's manifest data.</param>
        /// <param name="packagePath">The path to the plugin's package directory.</param>
        public PluginPackage(PluginManifest manifest, string packagePath)
        {
            Manifest = manifest;
            PackagePath = packagePath;
            IsActive = false; // Plugins are inactive by default until explicitly loaded.
        }
    }
}
