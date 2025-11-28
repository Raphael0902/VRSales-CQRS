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

using MediatR;

namespace StorIA.Core.Application.Commands
{
    /// <summary>
    /// Represents a command to create a new workflow definition.
    /// </summary>
    /// <param name="Name">The human-readable name of the workflow.</param>
    /// <param name="TriggerEvent">The specific domain event name that will trigger an instance of this workflow.</param>
    /// <param name="BpmnDefinition">The workflow logic, defined as an XML string conforming to the BPMN 2.0 standard.</param>
    /// <param name="IsActive">A flag indicating whether the workflow should be active and listen for trigger events upon creation.</param>
    /// <remarks>
    /// This command encapsulates all the information needed to define a new business workflow.
    /// The handler for this command will create a <see cref="Core.Domain.Entities.WorkflowDefinition"/>,
    /// persist it, and potentially deploy it to a workflow engine like Zeebe. The command returns the
    /// unique identifier of the newly created workflow definition.
    /// </remarks>
    public record CreateWorkflowCommand(
        string Name,
        string TriggerEvent,
        string BpmnDefinition,
        bool IsActive
    ) : IRequest<Guid>;
}
