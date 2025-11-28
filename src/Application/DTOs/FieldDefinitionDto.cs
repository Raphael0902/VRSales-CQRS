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

using DataType = StorIA.Core.Domain.Entities.DataType;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a field definition within a dynamic entity schema.
    /// </summary>
    /// <remarks>
    /// This DTO is the client-facing representation of a <see cref="Core.Domain.Entities.FieldDefinition"/>.
    /// It is used to transfer schema information to and from the API, allowing clients to understand
    /// the structure of dynamic entities.
    /// </remarks>
    public class FieldDefinitionDto
    {
        /// <summary>Gets or sets the unique identifier of the field definition.</summary>
        public Guid Id { get; set; }

        /// <summary>Gets or sets the ID of the entity schema this field belongs to.</summary>
        public Guid EntitySchemaId { get; set; }

        /// <summary>Gets or sets the name of the field.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the data type of the field.</summary>
        public DataType Type { get; set; }

        /// <summary>Gets or sets a value indicating whether this field is required.</summary>
        public bool IsRequired { get; set; }

        /// <summary>Gets or sets a JSON string with type-specific options (e.g., for enums).</summary>
        public string? OptionsJson { get; set; }

        /// <summary>Gets or sets a regex string for field validation.</summary>
        public string? ValidationRegex { get; set; }

        /// <summary>Gets or sets the default value for the field.</summary>
        public string? DefaultValue { get; set; }
    }
}
