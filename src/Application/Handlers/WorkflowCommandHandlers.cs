/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Services;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles commands related to creating and updating workflows.
    /// </summary>
    /// <remarks>
    /// This class implements MediatR handlers for workflow-related commands, ensuring that
    /// business logic for workflow management is centralized and consistent. It interacts with the
    /// persistence layer via the Unit of Work pattern and enforces tenant-based access control.
    /// </remarks>
    /// <threadsafety>
    /// The handlers are designed to be thread-safe for individual requests. Each request is processed
    /// independently, and the unit of work ensures transactional integrity for database operations.
    /// </threadsafety>
    public class WorkflowCommandHandlers :
        IRequestHandler<CreateWorkflowCommand, Guid>,
        IRequestHandler<UpdateWorkflowCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowCommandHandlers"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database transactions.</param>
        /// <param name="userResolver">The service for resolving the current user and tenant.</param>
        public WorkflowCommandHandlers(IUnitOfWork unitOfWork, IUserResolverService userResolver)
        {
            _unitOfWork = unitOfWork;
            _userResolver = userResolver;
        }

        /// <summary>
        /// Handles the creation of a new workflow.
        /// </summary>
        /// <param name="request">The command containing the details of the new workflow.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the
        /// unique identifier of the newly created workflow.
        /// </returns>
        public async Task<Guid> Handle(CreateWorkflowCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var workflow = new Workflow(
                tenantId,
                request.Name,
                request.TriggerEvent,
                request.BpmnDefinition,
                request.IsActive
            );

            await _unitOfWork.Workflows.AddAsync(workflow);
            await _unitOfWork.CompleteAsync();

            return workflow.Id;
        }

        /// <summary>
        /// Handles the update of an existing workflow.
        /// </summary>
        /// <param name="request">The command containing the updated details of the workflow.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <exception cref="NotFoundException">Thrown if the workflow with the specified ID is not found.</exception>
        /// <exception cref="ForbiddenAccessException">Thrown if the workflow does not belong to the current tenant.</exception>
        public async Task Handle(UpdateWorkflowCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var workflow = await _unitOfWork.Workflows.GetByIdAsync(request.Id);

            if (workflow == null)
            {
                throw new NotFoundException(nameof(Workflow), request.Id);
            }

            // SECURITY: Ensures that a user can only update workflows belonging to their own tenant.
            if (workflow.TenantId != tenantId)
            {
                throw new ForbiddenAccessException();
            }

            workflow.Update(
                request.Name,
                request.TriggerEvent,
                request.BpmnDefinition,
                request.IsActive
            );

            _unitOfWork.Workflows.Update(workflow);
            await _unitOfWork.CompleteAsync();
        }
    }
}
