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
namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for the Unit of Work pattern.
    /// It groups multiple repository operations into a single transaction,
    /// ensuring data consistency.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Gets the repository for Item entities.
        /// </summary>
        IItemRepository Items { get; }

        /// <summary>
        /// Gets the repository for User entities.
        /// </summary>
        IUserRepository Users { get; }

        /// <summary>
        /// Gets the repository for Refresh Token entities.
        /// </summary>
        IRefreshTokenRepository RefreshTokens { get; }

        /// <summary>
        /// Gets the repository for Workflow entities.
        /// </summary>
        IWorkflowRepository Workflows { get; }

        /// <summary>
        /// Gets the repository for FieldDefinition entities.
        /// </summary>
        IFieldDefinitionRepository FieldDefinitions { get; }

        /// <summary>
        /// Gets the repository for Role entities.
        /// </summary>
        IRoleRepository Roles { get; }

        /// <summary>
        /// Gets the repository for Permission entities.
        /// </summary>
        IPermissionRepository Permissions { get; }

        /// <summary>
        /// Gets the repository for EntitySchema entities.
        /// </summary>
        IEntitySchemaRepository EntitySchemas { get; }

        /// <summary>
        /// Gets the repository for FieldValue entities.
        /// </summary>
        IFieldValueRepository FieldValues { get; }

        /// <summary>
        /// Gets the repository for Policy entities.
        /// </summary>
        IPolicyRepository Policies { get; }

        /// <summary>
        /// Gets the repository for Tenant entities.
        /// </summary>
        ITenantRepository Tenants { get; }

        /// <summary>
        /// Gets the repository for AttributeMapping entities.
        /// </summary>
        IAttributeMappingRepository AttributeMappings { get; }

        /// <summary>
        /// Saves all changes made in this context to the underlying database.
        /// </summary>
        /// <returns>A task that represents the asynchronous save operation. 
        /// The task result contains the number of state entries written to the database.</returns>
        Task<int> CompleteAsync();
    }
}
