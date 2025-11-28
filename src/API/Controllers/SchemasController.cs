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

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Queries;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for the Schema-as-a-Service module.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Allows tenants to extend the data model of standard entities (e.g., Products, Customers)
    /// by defining custom fields and validation rules at runtime.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/schemas")]
    [Authorize]
    public class SchemasController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="SchemasController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public SchemasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves the complete schema definition for an entity, including standard and custom fields.
        /// </summary>
        /// <param name="entityName">The name of the entity (e.g., "Product").</param>
        /// <returns>The schema definition.</returns>
        [HttpGet("{entityName}")]
        [ProducesResponseType(typeof(EntitySchemaDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetSchema(string entityName)
        {
            var query = new GetSchemaQuery(entityName);
            var result = await _mediator.Send(query);
            return result != null ? Ok(result) : NotFound();
        }

        /// <summary>
        /// Adds a new custom field definition to an entity schema.
        /// </summary>
        /// <param name="entityName">The target entity.</param>
        /// <param name="request">The field definition details.</param>
        /// <returns>The ID of the created field definition.</returns>
        [HttpPost("{entityName}/fields")]
        [ProducesResponseType(typeof(Guid), 201)]
        public async Task<IActionResult> CreateField(string entityName, [FromBody] CreateFieldRequestDto request)
        {
            var command = new CreateFieldCommand(entityName, request.Name, request.Type, request.IsRequired, request.ParentId, request.OptionsJson, request.ValidationRegex, request.DefaultValue);
            var fieldId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetSchema), new { entityName }, new { id = fieldId });
        }

        /// <summary>
        /// Updates an existing custom field definition.
        /// </summary>
        /// <param name="entityName">The target entity.</param>
        /// <param name="fieldName">The name of the field to update.</param>
        /// <param name="request">The updated properties.</param>
        /// <returns>No Content.</returns>
        [HttpPut("{entityName}/fields/{fieldName}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> UpdateField(string entityName, string fieldName, [FromBody] UpdateFieldRequestDto request)
        {
            var command = new UpdateFieldCommand(entityName, fieldName, request.IsRequired, request.OptionsJson, request.ValidationRegex, request.DefaultValue);
            await _mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Removes a custom field from an entity schema.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Warning:</b> Deleting a field definition does not automatically delete the data stored in that field for existing records.
        /// </para>
        /// </remarks>
        /// <param name="entityName">The target entity.</param>
        /// <param name="fieldName">The field to remove.</param>
        /// <returns>No Content.</returns>
        [HttpDelete("{entityName}/fields/{fieldName}")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteField(string entityName, string fieldName)
        {
            var command = new DeleteFieldCommand(entityName, fieldName);
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
