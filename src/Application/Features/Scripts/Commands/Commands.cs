using System;

using MediatR;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Features.Scripts.Commands
{
    /// <summary>
    /// Represents a command to create a new script.
    /// </summary>
    /// <remarks>
    /// This command is used to add a new server-side script to the system, which can then be
    /// attached to hooks to extend or modify application behavior.
    /// </remarks>
    public class CreateScriptCommand : IRequest<Guid>
    {
        /// <summary>Gets or sets the name of the script.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the source code of the script.</summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>Gets or sets the programming language of the script.</summary>
        public ScriptLanguage Language { get; set; }
    }

    /// <summary>
    /// Represents a command to create a new hook, associating a script with a specific event.
    /// </summary>
    /// <remarks>
    /// Hooks allow custom scripts to be executed at specific points in the application's lifecycle
    /// (e.g., "before:CreateItem", "after:UpdateUser"). This command registers a script to be
    /// triggered by a named hook.
    /// </remarks>
    public class CreateHookCommand : IRequest<Guid>
    {
        /// <summary>Gets or sets the name of the hook to attach the script to.</summary>
        public string HookName { get; set; } = string.Empty;

        /// <summary>Gets or sets the ID of the script to be executed.</summary>
        public Guid ScriptId { get; set; }
    }
}
