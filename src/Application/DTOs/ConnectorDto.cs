namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a plugin, previously referred to as a "connector".
    /// </summary>
    /// <remarks>
    /// This DTO provides a client-friendly representation of a discovered plugin package.
    /// It exposes key metadata from the plugin's manifest, such as its name, version, and description,
    /// as well as its current runtime status. This is typically used to display a list of available
    /// plugins in a management UI.
    /// </remarks>
    public class ConnectorDto
    {
        /// <summary>Gets or sets the name of the plugin.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the version of the plugin.</summary>
        public string Version { get; set; } = string.Empty;

        /// <summary>Gets or sets the plugin's description.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Gets or sets a value indicating whether the plugin is currently loaded and active in the system.</summary>
        public bool IsActive { get; set; }
    }
}
