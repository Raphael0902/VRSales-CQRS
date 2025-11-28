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
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a repository that handles data access for EntitySchema entities.
    /// </summary>
    public interface IEntitySchemaRepository
    {
        /// <summary>
        /// Finds an entity schema by its name.
        /// </summary>
        /// <param name="name">The name of the schema to find (e.g., "Item").</param>
        /// <returns>The EntitySchema, or null if not found.</returns>
        Task<EntitySchema?> GetByNameAsync(string name);

        /// <summary>
        /// Adds a new entity schema.
        /// </summary>
        /// <param name="schema">The schema to add.</param>
        Task AddAsync(EntitySchema schema);

        /// <summary>
        /// Finds an entity schema by its name, including its field definitions.
        /// </summary>
        /// <param name="name">The name of the schema to find (e.g., "Item").</param>
        /// <returns>The EntitySchema with its fields, or null if not found.</returns>
        Task<EntitySchema?> GetByNameWithFieldsAsync(string name);

        /// <summary>
        /// Finds an entity schema by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the entity schema to find.</param>
        /// <returns>The EntitySchema, or null if not found.</returns>
        Task<EntitySchema?> GetByIdAsync(Guid id);
    }
}
