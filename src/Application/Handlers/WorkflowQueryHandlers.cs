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
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles queries related to retrieving workflow definitions.
    /// </summary>
    /// <remarks>
    /// This class implements the IRequestHandler interface from MediatR to process queries
    /// for workflow data. It is responsible for fetching data from the persistence layer
    /// and mapping it to data transfer objects (DTOs) for presentation.
    /// </remarks>
    /// <threadsafety>
    /// This handler is thread-safe for individual requests. It does not maintain any state
    /// between calls, and dependencies are resolved per request.
    /// </threadsafety>
    public class WorkflowQueryHandlers : IRequestHandler<GetWorkflowByIdQuery, WorkflowDto?>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowQueryHandlers"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for accessing the database.</param>
        public WorkflowQueryHandlers(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Handles the retrieval of a workflow by its unique identifier.
        /// </summary>
        /// <param name="request">The query containing the ID of the workflow to retrieve.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the
        /// <see cref="WorkflowDto"/> if the workflow is found; otherwise, null.
        /// </returns>
        /// <performance>
        /// The performance of this handler is directly related to the database query time for
        /// fetching a workflow by its primary key, which is expected to be highly efficient.
        /// </performance>
        public async Task<WorkflowDto?> Handle(GetWorkflowByIdQuery request, CancellationToken cancellationToken)
        {
            var workflow = await _unitOfWork.Workflows.GetByIdAsync(request.Id);

            if (workflow == null)
            {
                return null;
            }

            // Map the domain entity to a DTO to avoid exposing the domain model to the API layer.
            return new WorkflowDto(
                workflow.Id,
                workflow.Name,
                workflow.TriggerEvent,
                workflow.BpmnDefinition,
                workflow.IsActive
            );
        }
    }
}
