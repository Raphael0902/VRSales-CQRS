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
using System.Threading.Tasks;

using AutoMapper;

using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Handlers;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Queries;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing inventory items (Product Master Data).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Implements CQRS pattern for separation of write (Commands) and read (Queries) operations.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class ItemsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ItemsController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        /// <param name="mapper">The AutoMapper instance.</param>
        public ItemsController(
            IMediator mediator,
            IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        /// <summary>
        /// Creates a new item in the inventory catalog.
        /// </summary>
        /// <param name="request">The item creation details.</param>
        /// <returns>The ID of the newly created item.</returns>
        [HttpPost]
        [HasPermission("item.create")]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateItem([FromBody] CreateItemRequestDto request)
        {
            // MAPPING: Convert DTO to internal Command.
            var command = _mapper.Map<CreateItemCommand>(request);

            // DISPATCH: Send command to handler.
            var itemId = await _mediator.Send(command, HttpContext.RequestAborted);

            // RESPONSE: 201 Created with Location header.
            return CreatedAtAction(nameof(GetItemById), new { id = itemId }, new { id = itemId });
        }

        /// <summary>
        /// Retrieves detailed information about a specific item.
        /// </summary>
        /// <param name="id">The item ID.</param>
        /// <returns>The item details.</returns>
        [HttpGet("{id:guid}")]
        [HasPermission("item.read")]
        [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetItemById(Guid id)
        {
            var query = new GetItemByIdQuery { Id = id };
            var itemDto = await _mediator.Send(query, HttpContext.RequestAborted);

            if (itemDto == null)
            {
                return NotFound();
            }

            return Ok(itemDto);
        }

        /// <summary>
        /// Retrieves a paginated list of all inventory items.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Note:</b> This endpoint currently throws NotImplementedException as it is under refactoring.
        /// </para>
        /// </remarks>
        /// <param name="queryParams">Filter parameters.</param>
        /// <returns>A paginated list of items.</returns>
        [HttpGet]
        [HasPermission("item.read")]
        [ProducesResponseType(typeof(PagedResult<ItemDto>), StatusCodes.Status200OK)]
        public IActionResult GetAllItems([FromQuery] QueryParameters queryParams)
        {
            // TODO: Implement dedicated query against Read Model.
            throw new NotImplementedException("This endpoint is under construction. A dedicated query and handler are being created.");
        }

        /// <summary>
        /// Updates the attributes of an existing item.
        /// </summary>
        /// <param name="id">The item ID.</param>
        /// <param name="request">The update details.</param>
        /// <returns>No Content.</returns>
        [HttpPut("{id:guid}")]
        [HasPermission("item.update")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateItem(Guid id, [FromBody] UpdateItemRequestDto request)
        {
            try
            {
                var command = new UpdateItemCommand
                {
                    Id = id,
                    Name = request.Name,
                    Attributes = request.Attributes
                };
                await _mediator.Send(command, HttpContext.RequestAborted);
                return NoContent();
            }
            catch (ValidationException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Deletes an item from the inventory.
        /// </summary>
        /// <param name="id">The item ID.</param>
        /// <returns>No Content.</returns>
        [HttpDelete("{id:guid}")]
        [HasPermission("item.delete")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteItem(Guid id)
        {
            try
            {
                var command = new DeleteItemCommand { Id = id };
                await _mediator.Send(command, HttpContext.RequestAborted);
                return NoContent();
            }
            catch (ValidationException)
            {
                return NotFound();
            }
        }
    }
}
