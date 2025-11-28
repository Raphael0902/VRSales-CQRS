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
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries;
using StorIA.Core.Application.Services;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Handlers
{
    /// <summary>
    /// Handles commands and queries related to the dynamic entity schema.
    /// This includes creating, updating, deleting fields, and querying schemas.
    /// </summary>
    /// <remarks>
    /// This class implements the CQRS pattern using MediatR. It is responsible for the orchestration
    /// of schema-related operations, interacting with the persistence layer through the Unit of Work pattern.
    /// All operations are tenant-aware, ensuring data isolation.
    /// </remarks>
    /// <threadsafety>
    /// The methods in this class are designed to be thread-safe for a single request.
    /// Concurrency control for data persistence is managed by the underlying database and Entity Framework Core.
    /// </threadsafety>
    public class SchemaHandlers :
        IRequestHandler<GetSchemaQuery, EntitySchemaDto?>,
        IRequestHandler<CreateFieldCommand, Guid>,
        IRequestHandler<UpdateFieldCommand>,
        IRequestHandler<DeleteFieldCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserResolverService _userResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="SchemaHandlers"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for database operations.</param>
        /// <param name="userResolver">The service to resolve the current user and tenant.</param>
        public SchemaHandlers(IUnitOfWork unitOfWork, IUserResolverService userResolver)
        {
            _unitOfWork = unitOfWork;
            _userResolver = userResolver;
        }

        /// <summary>
        /// Handles the retrieval of a specific entity schema.
        /// </summary>
        /// <param name="request">The query containing the name of the entity schema to retrieve.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the
        /// <see cref="EntitySchemaDto"/> if found; otherwise, null.
        /// </returns>
        /// <performance>
        /// This operation performs a database query to find the schema and its associated fields.
        /// The performance is dependent on the database indexing of the entity schema name.
        /// </performance>
        public async Task<EntitySchemaDto?> Handle(GetSchemaQuery request, CancellationToken cancellationToken)
        {
            var schema = await _unitOfWork.EntitySchemas.GetByNameAsync(request.EntityName);
            if (schema == null) return null;

            // Maps the domain entity to a data transfer object.
            return new EntitySchemaDto(
                schema.Id,
                schema.Name,
                schema.Description,
                schema.FieldDefinitions.Select(fd => new FieldDefinitionDto
                {
                    Id = fd.Id,
                    Name = fd.Name,
                    Type = fd.Type,
                    IsRequired = fd.IsRequired,
                    OptionsJson = fd.OptionsJson,
                    ValidationRegex = fd.ValidationRegex,
                    DefaultValue = fd.DefaultValue,
                    EntitySchemaId = schema.Id
                }).ToList()
            );
        }

        /// <summary>
        /// Handles the creation of a new field definition within an entity schema.
        /// </summary>
        /// <remarks>
        /// If the specified entity schema does not exist, it will be created automatically.
        /// This ensures that fields can be added to new or existing schemas seamlessly.
        /// </remarks>
        /// <param name="request">The command containing the details of the field to create.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the
        /// unique identifier of the newly created field definition.
        /// </returns>
        public async Task<Guid> Handle(CreateFieldCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userResolver.GetTenantId();
            var schema = await _unitOfWork.EntitySchemas.GetByNameAsync(request.EntityName);
            if (schema == null)
            {
                // RATIONALE: Auto-creation of schemas simplifies the client-side logic.
                // Instead of requiring a two-step process (create schema, then add field),
                // the system ensures the schema exists before adding the field.
                schema = new EntitySchema(tenantId, request.EntityName, $"Schema for {request.EntityName}");
                await _unitOfWork.EntitySchemas.AddAsync(schema);
            }

            var field = new FieldDefinition(
                tenantId,
                schema.Id,
                request.Name,
                request.Type,
                request.IsRequired,
                null, // ParentId is not supported in this handler.
                request.OptionsJson,
                request.ValidationRegex,
                request.DefaultValue
            );

            await _unitOfWork.FieldDefinitions.AddAsync(field);
            await _unitOfWork.CompleteAsync();

            return field.Id;
        }

        /// <summary>
        /// Handles the update of an existing field definition.
        /// </summary>
        /// <param name="request">The command containing the updated details of the field.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        /// <exception cref="NotFoundException">
        /// Thrown when the field definition to be updated is not found.
        /// </exception>
        public async Task Handle(UpdateFieldCommand request, CancellationToken cancellationToken)
        {
            var field = await _unitOfWork.FieldDefinitions.GetByEntityAndFieldNameAsync(request.EntityName, request.FieldName);
            if (field == null) throw new NotFoundException(nameof(FieldDefinition), request.FieldName);

            // This is a simplified update. A real implementation would be more granular
            // and might involve updating properties of the existing 'field' entity.
            // For now, we are creating a new one to demonstrate the logic flow.
            var updatedField = new FieldDefinition(
               field.TenantId,
               field.EntitySchemaId,
               field.Name, // NOTE: In this simplified version, the name is not updatable.
               field.Type, // NOTE: The type is also not updatable here.
               request.IsRequired,
               field.ParentId,
               request.OptionsJson,
               request.ValidationRegex,
               request.DefaultValue
           );

            // The Update method in the repository should handle the replacement of the old entity with the new one.
            _unitOfWork.FieldDefinitions.Update(updatedField);
            await _unitOfWork.CompleteAsync();
        }

        /// <summary>
        /// Handles the deletion of a field definition.
        /// </summary>
        /// <param name="request">The command containing the identifiers for the field to delete.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task Handle(DeleteFieldCommand request, CancellationToken cancellationToken)
        {
            var field = await _unitOfWork.FieldDefinitions.GetByEntityAndFieldNameAsync(request.EntityName, request.FieldName);
            if (field != null)
            {
                _unitOfWork.FieldDefinitions.Remove(field);
                await _unitOfWork.CompleteAsync();
            }
            // If the field is not found, the operation is considered idempotent and completes without error.
        }
    }
}
