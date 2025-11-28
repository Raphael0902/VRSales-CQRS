using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Features.Scripts.Commands;
using StorIA.Core.Application.Features.Scripts.Queries;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Features.Scripts.Handlers
{
    /// <summary>
    /// Handles all CRUD operations and queries related to Hooks.
    /// </summary>
    public class HookHandler : IRequestHandler<GetHookByIdQuery, Hook>,
                               IRequestHandler<GetAllHooksQuery, IEnumerable<Hook>>,
                               IRequestHandler<UpdateHookCommand>,
                               IRequestHandler<DeleteHookCommand>
    {
        private readonly IScriptRepository _scriptRepository;
        private readonly IUserResolverService _userResolver;

        public HookHandler(IScriptRepository scriptRepository, IUserResolverService userResolver)
        {
            _scriptRepository = scriptRepository;
            _userResolver = userResolver;
        }

        public async Task<Hook> Handle(GetHookByIdQuery request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var hook = await _scriptRepository.GetHookByIdAsync(request.Id, tenantId);
            if (hook == null)
            {
                throw new NotFoundException(nameof(Hook), request.Id);
            }
            return hook;
        }

        public async Task<IEnumerable<Hook>> Handle(GetAllHooksQuery request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            return await _scriptRepository.GetAllHooksAsync(tenantId);
        }

        public async Task Handle(UpdateHookCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var hook = await _scriptRepository.GetHookByIdAsync(request.Id, tenantId);
            if (hook != null)
            {
                hook.HookName = request.HookName;
                hook.ScriptId = request.ScriptId;
                await _scriptRepository.UpdateHookAsync(hook);
            }
        }

        public async Task Handle(DeleteHookCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            await _scriptRepository.DeleteHookAsync(request.Id, tenantId);
        }
    }
}
