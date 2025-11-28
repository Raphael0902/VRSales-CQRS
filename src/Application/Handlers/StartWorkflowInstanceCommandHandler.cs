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

using MassTransit;

using MediatR;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Messages;
using StorIA.Core.Application.Services;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles the command to start a new instance of a workflow.
    /// </summary>
    /// <remarks>
    /// This handler is responsible for validating the existence of a workflow, ensuring it belongs to the correct tenant,
    /// and publishing a message to a message broker to trigger the workflow asynchronously. This decouples the
    /// command submission from the actual workflow execution.
    /// </remarks>
    /// <threadsafety>
    /// This handler is thread-safe for a single request. State is not shared across instances.
    /// </threadsafety>
    public class StartWorkflowInstanceCommandHandler : IRequestHandler<StartWorkflowInstanceCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="StartWorkflowInstanceCommandHandler"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database operations.</param>
        /// <param name="publishEndpoint">The MassTransit endpoint for publishing messages.</param>
        /// <param name="userResolver">The service to resolve the current user and tenant.</param>
        public StartWorkflowInstanceCommandHandler(IUnitOfWork unitOfWork, IPublishEndpoint publishEndpoint, IUserResolverService userResolver)
        {
            _unitOfWork = unitOfWork;
            _publishEndpoint = publishEndpoint;
            _userResolver = userResolver;
        }

        /// <summary>
        /// Handles the <see cref="StartWorkflowInstanceCommand"/>.
        /// </summary>
        /// <param name="request">The command containing the workflow ID and variables.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains a correlation ID
        /// that can be used to track the asynchronous start of the workflow.
        /// </returns>
        /// <exception cref="NotFoundException">
        /// Thrown if the specified workflow is not found or does not belong to the current tenant.
        /// </exception>
        /// <performance>
        /// The handler performs a single database lookup for the workflow. The primary latency will be from
        /// the message publishing operation, which is network-dependent.
        /// </performance>
        public async Task<string> Handle(StartWorkflowInstanceCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var workflow = await _unitOfWork.Workflows.GetByIdAsync(request.WorkflowId);

            // SECURITY: Ensure the workflow exists and belongs to the current tenant to prevent unauthorized access.
            if (workflow == null || workflow.TenantId != tenantId)
            {
                throw new NotFoundException(nameof(Workflow), request.WorkflowId);
            }

            var message = new TriggerWorkflowMessage(
                tenantId,
                $"ManualStart_{workflow.Name}", // RATIONALE: A distinct trigger name for manual starts helps in diagnostics and specialized handling.
                request.Variables
            );

            // Publish the message to the bus for an external worker to process.
            // This decouples the API from the workflow engine.
            await _publishEndpoint.Publish(message, cancellationToken);

            var correlationId = Guid.NewGuid().ToString();
            // DESIGN: In a real-world scenario, this correlation ID would be logged and potentially returned
            // to the client to allow them to query the status of the workflow initiation.
            return correlationId;
        }
    }
}
