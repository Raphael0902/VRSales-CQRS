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
    /// Handles all CRUD operations and queries related to Scripts.
    /// </summary>
    public class ScriptHandler : IRequestHandler<GetScriptByIdQuery, Script>,
                                  IRequestHandler<GetAllScriptsQuery, IEnumerable<Script>>,
                                  IRequestHandler<UpdateScriptCommand>,
                                  IRequestHandler<DeleteScriptCommand>
    {
        private readonly IScriptRepository _scriptRepository;
        private readonly IUserResolverService _userResolver;

        public ScriptHandler(IScriptRepository scriptRepository, IUserResolverService userResolver)
        {
            _scriptRepository = scriptRepository;
            _userResolver = userResolver;
        }

        public async Task<Script> Handle(GetScriptByIdQuery request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var script = await _scriptRepository.GetScriptByIdAsync(request.Id, tenantId);
            if (script == null)
            {
                throw new NotFoundException(nameof(Script), request.Id);
            }
            return script;
        }

        public async Task<IEnumerable<Script>> Handle(GetAllScriptsQuery request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            return await _scriptRepository.GetAllScriptsAsync(tenantId);
        }

        public async Task Handle(UpdateScriptCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var script = await _scriptRepository.GetScriptByIdAsync(request.Id, tenantId);
            if (script != null)
            {
                script.Name = request.Name;
                script.Content = request.Content;
                script.Language = request.Language;
                await _scriptRepository.UpdateScriptAsync(script);
            }
        }

        public async Task Handle(DeleteScriptCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            await _scriptRepository.DeleteScriptAsync(request.Id, tenantId);
        }
    }
}
