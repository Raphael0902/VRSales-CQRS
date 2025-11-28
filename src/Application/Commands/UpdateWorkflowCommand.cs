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
    /// Represents a command to update an existing workflow definition.
    /// </summary>
    /// <param name="Id">The unique identifier of the workflow definition to update.</param>
    /// <param name="Name">The updated human-readable name for the workflow.</param>
    /// <param name="TriggerEvent">The updated domain event name that triggers the workflow.</param>
    /// <param name="BpmnDefinition">The updated BPMN 2.0 XML definition for the workflow logic.</param>
    /// <param name="IsActive">The updated status indicating if the workflow is active.</param>
    /// <remarks>
    /// This command is used to modify all properties of a <see cref="Core.Domain.Entities.WorkflowDefinition"/>.
    /// The handler will find the existing definition, apply the changes, and persist them.
    /// Depending on the implementation, this might also trigger a redeployment of the workflow in the workflow engine.
    /// </remarks>
    public record UpdateWorkflowCommand(
        Guid Id,
        string Name,
        string TriggerEvent,
        string BpmnDefinition,
        bool IsActive
    ) : IRequest;
}
