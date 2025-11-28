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
using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for handling inventory movements (Check-in/Check-out).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Manages the physical flow of stock items, tracking who moved what and when.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class MovementsController : ControllerBase
    {
        private readonly IMovementService _movementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementsController"/> class.
        /// </summary>
        /// <param name="movementService">The movement domain service.</param>
        public MovementsController(IMovementService movementService)
        {
            _movementService = movementService;
        }

        /// <summary>
        /// Registers a stock dispatch (checkout).
        /// </summary>
        /// <param name="request">The movement details.</param>
        /// <returns>Accepted if processed.</returns>
        [HttpPost("checkout")]
        [HasPermission("movement.create")]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RegisterCheckout([FromBody] RegisterMovementRequestDto request)
        {
            try
            {
                await _movementService.RegisterCheckoutAsync(request);
                return Accepted();
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Registers a stock return (check-in).
        /// </summary>
        /// <param name="request">The movement details.</param>
        /// <returns>Accepted if processed.</returns>
        [HttpPost("checkin")]
        [HasPermission("movement.create")]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RegisterCheckIn([FromBody] RegisterMovementRequestDto request)
        {
            try
            {
                await _movementService.RegisterCheckInAsync(request);
                return Accepted();
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves the movement history for a specific item.
        /// </summary>
        /// <param name="itemId">The item ID.</param>
        /// <returns>A list of movements.</returns>
        [HttpGet("by-item/{itemId:guid}")]
        [HasPermission("movement.read")]
        [ProducesResponseType(typeof(IEnumerable<MovementDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMovementsByItem(Guid itemId)
        {
            var movements = await _movementService.GetMovementsByItemIdAsync(itemId);
            return Ok(movements);
        }

        /// <summary>
        /// Retrieves the movement history performed by a specific user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>A list of movements.</returns>
        [HttpGet("by-user/{userId:guid}")]
        [HasPermission("movement.read")]
        [ProducesResponseType(typeof(IEnumerable<MovementDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMovementsByUser(Guid userId)
        {
            var movements = await _movementService.GetMovementsByUserIdAsync(userId);
            return Ok(movements);
        }

        /// <summary>
        /// Retrieves details of a single movement record.
        /// </summary>
        /// <param name="id">The movement ID.</param>
        /// <returns>The movement details.</returns>
        [HttpGet("{id:guid}", Name = "GetMovementById")]
        [HasPermission("movement.read")]
        [ProducesResponseType(typeof(MovementDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMovementById(Guid id)
        {
            var movement = await _movementService.GetMovementByIdAsync(id);
            if (movement == null) return NotFound();
            return Ok(movement);
        }

        /// <summary>
        /// Retrieves a paginated list of all system movements.
        /// </summary>
        /// <param name="queryParams">Filter and paging parameters.</param>
        /// <returns>A paginated result.</returns>
        [HttpGet]
        [HasPermission("movement.read")]
        [ProducesResponseType(typeof(PagedResult<MovementDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllMovements([FromQuery] QueryParameters queryParams)
        {
            var pagedResult = await _movementService.GetAllMovementsAsync(queryParams);
            return Ok(pagedResult);
        }
    }
}
