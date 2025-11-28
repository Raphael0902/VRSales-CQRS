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
    /// Defines a named collection of dynamic fields (e.g., "Product Attributes", "User Preferences").
    /// </summary>
    public class EntitySchema : BaseEntity
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// The unique name of the schema within the tenant (e.g., "HardwareSpecifications").
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Description of the schema's purpose.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Schema version number for evolution.
        /// </summary>
        public int Version { get; private set; }

        /// <summary>
        /// Collection of field definitions belonging to this schema.
        /// </summary>
        public virtual ICollection<FieldDefinition> FieldDefinitions { get; private set; } = new List<FieldDefinition>();

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private EntitySchema()
        {
            Name = string.Empty;
            Description = string.Empty;
        }

        /// <summary>
        /// Creates a new entity schema.
        /// </summary>
        public EntitySchema(Guid tenantId, string name, string description)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Name = name;
            Description = description;
            Version = 1;
        }
    }
}
