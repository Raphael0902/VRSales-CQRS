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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Defines the schema and validation rules for a custom dynamic field.
    /// </summary>
    /// <remarks>
    /// Part of the "Schema-as-a-Service" feature, allowing tenants to extend entities
    /// with custom data points without altering the database schema.
    /// </remarks>
    public class FieldDefinition : BaseEntity
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Foreign key referencing the parent schema (e.g., "User Profile").
        /// </summary>
        public Guid EntitySchemaId { get; private set; }

        /// <summary>
        /// Navigation property to the parent schema.
        /// </summary>
        public virtual EntitySchema EntitySchema { get; private set; }

        /// <summary>
        /// The unique internal name of the field (key).
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// The data type of the field (e.g., String, Number).
        /// </summary>
        public DataType Type { get; private set; }

        /// <summary>
        /// Indicates if a value is mandatory for this field.
        /// </summary>
        public bool IsRequired { get; private set; }

        /// <summary>
        /// Optional parent field ID for nested structures or complex types.
        /// </summary>
        public Guid? ParentId { get; private set; }

        /// <summary>
        /// Navigation property to the parent field definition.
        /// </summary>
        public virtual FieldDefinition Parent { get; private set; }

        /// <summary>
        /// Collection of child field definitions (for Object/Array types).
        /// </summary>
        public virtual ICollection<FieldDefinition> Children { get; private set; } = new List<FieldDefinition>();

        /// <summary>
        /// JSON string containing valid options for Enum/Select types.
        /// </summary>
        public string? OptionsJson { get; private set; }

        /// <summary>
        /// Regex pattern for validation.
        /// </summary>
        public string? ValidationRegex { get; private set; }

        /// <summary>
        /// Default value if none is provided.
        /// </summary>
        public string? DefaultValue { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private FieldDefinition()
        {
            EntitySchema = null!;
            Name = string.Empty;
            Parent = null!;
        }

        /// <summary>
        /// Creates a new field definition.
        /// </summary>
        public FieldDefinition(
            Guid tenantId,
            Guid entitySchemaId,
            string name,
            DataType type,
            bool isRequired,
            Guid? parentId = null,
            string? optionsJson = null,
            string? validationRegex = null,
            string? defaultValue = null) : this()
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            EntitySchemaId = entitySchemaId;
            Name = name;
            Type = type;
            IsRequired = isRequired;
            ParentId = parentId;
            OptionsJson = optionsJson;
            ValidationRegex = validationRegex;
            DefaultValue = defaultValue;
        }
    }
}
