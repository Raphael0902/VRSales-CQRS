using System.Collections.Generic;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Entities.Plugins
{
    public class PluginManifest
    {
        public int ManifestVersion { get; set; }
        public string Id { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "Script" or "Native"
        public ScriptLanguage? Engine { get; set; }
        public string Main { get; set; } = string.Empty;
        public HookSettings Hooks { get; set; } = new();
        public PermissionSettings Permissions { get; set; } = new();
    }

    public class HookSettings
    {
        public List<string> Events { get; set; } = new List<string>();
        public List<string> Commands { get; set; } = new List<string>();
    }

    public class PermissionSettings
    {
        public List<string> Commands { get; set; } = new List<string>();
        public List<string> Queries { get; set; } = new List<string>();
        public List<string> Egress { get; set; } = new List<string>();
    }
}
