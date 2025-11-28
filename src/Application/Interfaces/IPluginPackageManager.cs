using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Application.DTOs.Plugins;

namespace StorIA.Core.Application.Interfaces
{
    public interface IPluginPackageManager
    {
        IEnumerable<PluginPackage> DiscoveredPlugins { get; }
        Task InstallPluginAsync(string packagePath);
        Task ActivatePluginAsync(string pluginId);
        Task DeactivatePluginAsync(string pluginId);
    }
}
