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
using System.Collections.Generic;

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to start a new instance of a defined workflow.
    /// </summary>
    /// <param name="WorkflowId">The unique identifier of the <see cref="Core.Domain.Entities.WorkflowDefinition"/> to instantiate.</param>
    /// <param name="Variables">
    /// A dictionary of variables to pass to the workflow instance. These variables provide the
    /// initial state and context for the workflow's execution.
    /// </param>
    /// <remarks>
    /// This command is used to manually initiate a business process that has been modeled as a workflow.
    /// The handler for this command will communicate with the underlying workflow engine (e.g., Zeebe)
    /// to create and start a new process instance based on the specified definition and initial variables.
    /// It returns a string, which is typically the unique identifier assigned to the new instance by the workflow engine.
    /// </remarks>
    public record StartWorkflowInstanceCommand(
        Guid WorkflowId,
        Dictionary<string, object> Variables
    ) : IRequest<string>;
}
