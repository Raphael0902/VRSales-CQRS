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
using System.ComponentModel.DataAnnotations;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents the request body for creating a new workflow definition.
    /// </summary>
    public record CreateWorkflowRequestDto(
        [Required] string Name,
        [Required] string TriggerEvent,
        [Required] string BpmnDefinition,
        bool IsActive = true
    );

    /// <summary>
    /// Represents the request body for updating an existing workflow definition.
    /// </summary>
    public record UpdateWorkflowRequestDto(
        [Required] string Name,
        [Required] string TriggerEvent,
        [Required] string BpmnDefinition,
        bool IsActive
    );

    /// <summary>
    /// Represents a Data Transfer Object for a workflow definition.
    /// </summary>
    public record WorkflowDto(
        Guid Id,
        string Name,
        string TriggerEvent,
        string BpmnDefinition,
        bool IsActive
    );
}
