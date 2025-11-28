using System;
using System.Collections.Generic;

using MediatR;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Scripts.Queries
{
    /// <summary>
    /// Represents a query to retrieve a hook by its ID.
    /// </summary>
    public class GetHookByIdQuery : IRequest<Hook>
    {
        /// <summary>Gets or sets the ID of the hook to retrieve.</summary>
        public Guid Id { get; set; }
    }

    /// <summary>
    /// Represents a query to retrieve all hooks.
    /// </summary>
    public class GetAllHooksQuery : IRequest<IEnumerable<Hook>>
    {
    }
}

namespace StorIA.Core.Application.Features.Scripts.Commands
{
    /// <summary>
    /// Represents a command to update an existing hook.
    /// </summary>
    public class UpdateHookCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the hook to update.</summary>
        public Guid Id { get; set; }
        /// <summary>Gets or sets the new name for the hook.</summary>
        public string HookName { get; set; } = string.Empty;
        /// <summary>Gets or sets the new script ID for the hook.</summary>
        public Guid ScriptId { get; set; }
    }

    /// <summary>
    /// Represents a command to delete a hook.
    /// </summary>
    public class DeleteHookCommand : IRequest
    {
        /// <summary>Gets or sets the ID of the hook to delete.</summary>
        public Guid Id { get; set; }
    }
}
