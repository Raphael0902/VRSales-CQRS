using System;
using System.Collections.Generic;

using MediatR;

using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Features.Scripts.Queries
{
    /// <summary>
    /// Represents a query to retrieve a script by its ID.
    /// </summary>
    public class GetScriptByIdQuery : IRequest<Script>
    {
        /// <summary>Gets or sets the ID of the script to retrieve.</summary>
        public Guid Id { get; set; }
    }

    /// <summary>
    /// Represents a query to retrieve all scripts.
    /// </summary>
    public class GetAllScriptsQuery : IRequest<IEnumerable<Script>>
    {
    }
}

namespace StorIA.Core.Application.Features.Scripts.Commands
{
    /// <summary>
    /// Represents a command to update an existing script.
    /// </summary>
    public class UpdateScriptCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the script to update.</summary>
        public Guid Id { get; set; }
        /// <summary>Gets or sets the new name for the script.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Gets or sets the new content for the script.</summary>
        public string Content { get; set; } = string.Empty;
        /// <summary>Gets or sets the new language for the script.</summary>
        public ScriptLanguage Language { get; set; }
    }

    /// <summary>
    /// Represents a command to delete a script.
    /// </summary>
    public class DeleteScriptCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the script to delete.</summary>
        public Guid Id { get; set; }
    }
}
