using System.Collections.Generic;
using StorIA.Core.Domain.Entities.Plugins;

namespace Infrastructure.Scripting.Core.Tests.Doubles
{
    public static class ManifestBuilder
    {
        public static PluginManifest Create(
            string id = "test-plugin",
            List<string>? commands = null,
            List<string>? queries = null,
            List<string>? egress = null)
        {
            return new PluginManifest
            {
                Id = id,
                Version = "1.0.0",
                Permissions = new PermissionSettings
                {
                    Commands = commands ?? new List<string>(),
                    Queries = queries ?? new List<string>(),
                    Egress = egress ?? new List<string>()
                }
            };
        }
    }
}
