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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Stores the concrete value for a dynamic field associated with a specific entity instance.
    /// </summary>
    public class FieldValue : BaseEntity
    {
        /// <summary>
        /// Foreign key referencing the definition of this field.
        /// </summary>
        public Guid FieldDefinitionId { get; private set; }

        /// <summary>
        /// Navigation property to the field definition.
        /// </summary>
        public virtual FieldDefinition FieldDefinition { get; private set; }

        /// <summary>
        /// The ID of the entity instance (e.g., ItemId, UserId) that owns this value.
        /// </summary>
        public Guid EntityId { get; private set; }

        /// <summary>
        /// The stored value, serialized as a string.
        /// </summary>
        public string Value { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private FieldValue()
        {
            FieldDefinition = null!;
            Value = string.Empty;
        }

        /// <summary>
        /// Creates a new field value.
        /// </summary>
        public FieldValue(Guid fieldDefinitionId, Guid entityId, string value) : this()
        {
            Id = Guid.NewGuid();
            FieldDefinitionId = fieldDefinitionId;
            EntityId = entityId;
            Value = value;
        }

        /// <summary>
        /// Updates the stored value.
        /// </summary>
        public void UpdateValue(string value)
        {
            Value = value;
        }
    }
}
