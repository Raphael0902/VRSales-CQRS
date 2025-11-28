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
using System.ComponentModel.DataAnnotations;

using StorIA.Core.Domain.Entities;

using DataType = StorIA.Core.Domain.Entities.DataType;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents the request body for creating a new field within a dynamic entity schema.
    /// </summary>
    public record CreateFieldRequestDto(
        [Required] string Name,
        [Required] DataType Type,
        bool IsRequired = false,
        Guid? ParentId = null,
        string? OptionsJson = null,
        string? ValidationRegex = null,
        string? DefaultValue = null
    );

    /// <summary>
    /// Represents the request body for updating an existing field within a dynamic entity schema.
    /// </summary>
    public record UpdateFieldRequestDto(
        bool IsRequired,
        string? OptionsJson = null,
        string? ValidationRegex = null,
        string? DefaultValue = null
    );

    /// <summary>
    /// Represents a Data Transfer Object for a complete entity schema, including its fields.
    /// </summary>
    public record EntitySchemaDto(
        Guid Id,
        string Name,
        string Description,
        ICollection<FieldDefinitionDto> Fields
    );
}
