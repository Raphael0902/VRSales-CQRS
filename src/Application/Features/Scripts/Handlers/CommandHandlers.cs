using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Scripts.Handlers
{
    /// <summary>
    /// Handles the command to create a new script.
    /// </summary>
    public class CreateScriptCommandHandler : IRequestHandler<Commands.CreateScriptCommand, Guid>
    {
        private readonly IScriptRepository _scriptRepository;
        private readonly IUserResolverService _userResolver;

        public CreateScriptCommandHandler(IScriptRepository scriptRepository, IUserResolverService userResolver)
        {
            _scriptRepository = scriptRepository;
            _userResolver = userResolver;
        }

        public async Task<Guid> Handle(Commands.CreateScriptCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var script = new Script
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = request.Name,
                Content = request.Content,
                Language = request.Language,
                CreatedAt = DateTime.UtcNow
            };
            await _scriptRepository.CreateScriptAsync(script);
            return script.Id;
        }
    }

    /// <summary>
    /// Handles the command to create a new hook.
    /// </summary>
    public class CreateHookCommandHandler : IRequestHandler<Commands.CreateHookCommand, Guid>
    {
        private readonly IScriptRepository _scriptRepository;
        private readonly IUserResolverService _userResolver;

        public CreateHookCommandHandler(IScriptRepository scriptRepository, IUserResolverService userResolver)
        {
            _scriptRepository = scriptRepository;
            _userResolver = userResolver;
        }

        public async Task<Guid> Handle(Commands.CreateHookCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var hook = new Hook
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                HookName = request.HookName,
                ScriptId = request.ScriptId,
                CreatedAt = DateTime.UtcNow
            };
            await _scriptRepository.CreateHookAsync(hook);
            return hook.Id;
        }
    }
}
