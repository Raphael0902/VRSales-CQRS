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

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents the request body for creating a new field definition within an entity schema.
    /// </summary>
    /// <remarks>
    /// This DTO is used by the "Schema-as-a-Service" API to allow clients to define custom
    /// fields for their dynamic entities. It includes all necessary properties, from basic
    /// metadata like name and type to advanced features like validation rules and default values.
    /// </remarks>
    public class CreateFieldDefinitionRequestDto
    {
        /// <summary>Gets or sets the unique identifier of the entity schema to which this field will be added.</summary>
        [Required]
        public Guid EntitySchemaId { get; set; }

        /// <summary>Gets or sets the name of the new field. It must be unique within the parent schema.</summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the data type for the new field.</summary>
        [Required]
        public AttributeType Type { get; set; }

        /// <summary>Gets or sets a value indicating whether this field is mandatory.</summary>
        public bool IsRequired { get; set; }

        /// <summary>Gets or sets a JSON string containing type-specific options (e.g., a list of values for an Enum).</summary>
        public string? OptionsJson { get; set; }

        /// <summary>Gets or sets a regular expression used for server-side validation.</summary>
        [StringLength(255)]
        public string? ValidationRegex { get; set; }

        /// <summary>Gets or sets the default value for this field, represented as a string.</summary>
        [StringLength(255)]
        public string? DefaultValue { get; set; }
    }
}
