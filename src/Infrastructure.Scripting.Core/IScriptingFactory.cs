using StorIA.Core.Domain.Entities.Plugins;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Infrastructure.Scripting.Core
{
    /// <summary>
    /// Defines a factory for creating and configuring scripting engine instances.
    /// Manages the lifecycle and dependency injection for script execution environments.
    /// </summary>
    public interface IScriptingFactory
    {
        /// <summary>
        /// Retrieves a raw scripting engine instance for the specified language.
        /// </summary>
        /// <param name="language">
        /// The target script language (e.g., JavaScript).
        /// </param>
        /// <returns>
        /// A configured instance of <see cref="IScriptingEngine"/> ready for execution.
        /// </returns>
        /// <exception cref="System.NotSupportedException">
        /// Thrown if the requested language is not supported by the factory.
        /// </exception>
        IScriptingEngine GetEngine(ScriptLanguage language);

        /// <summary>
        /// Retrieves a scripting engine instance configured specifically for a plugin.
        /// </summary>
        /// <param name="language">
        /// The target script language.
        /// </param>
        /// <param name="manifest">
        /// The plugin manifest containing metadata and permissions.
        /// The factory uses this to configure security proxies and restricted access policies.
        /// </param>
        /// <returns>
        /// A configured instance of <see cref="IScriptingEngine"/> with plugin-specific context injected.
        /// </returns>
        /// <exception cref="System.NotSupportedException">
        /// Thrown if the requested language is not supported.
        /// </exception>
        IScriptingEngine GetEngine(ScriptLanguage language, PluginManifest manifest);
    }
}
