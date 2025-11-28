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
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller to manage user lifecycles, profiles, and administrative actions.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This controller provides endpoints for user registration, profile management, and CRUD operations.
    /// Security is enforced via Role-Based Access Control (RBAC) using permissions (e.g., 'user.read', 'user.create').
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize] // DEFAULT SECURITY: All endpoints require authentication unless explicitly allowed.
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _context;
        private readonly IAuthorizationService _authorizationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersController"/> class.
        /// </summary>
        /// <param name="userService">Service for user domain logic.</param>
        /// <param name="context">Database context for direct checks (e.g., existency).</param>
        /// <param name="authorizationService">Service for imperative authorization checks.</param>
        public UsersController(IUserService userService, AppDbContext context, IAuthorizationService authorizationService)
        {
            _userService = userService;
            _context = context;
            _authorizationService = authorizationService;
        }

        /// <summary>
        /// Registers a new user in the system.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Bootstrap Logic:</b> If the system has zero users, this endpoint allows anonymous registration
        /// to create the initial administrator account.
        /// </para>
        /// <para>
        /// Once users exist, it enforces the <c>user.create</c> permission, requiring an authenticated admin to create new users.
        /// </para>
        /// </remarks>
        /// <param name="request">The user registration details.</param>
        /// <returns>The created user DTO.</returns>
        /// <response code="201">User successfully created.</response>
        /// <response code="401">Unauthorized (if users exist and caller is not logged in).</response>
        /// <response code="403">Forbidden (if users exist and caller lacks permission).</response>
        /// <response code="409">Conflict (e.g., email already exists).</response>
        [HttpPost]
        [AllowAnonymous] // We handle the conditional auth check imperatively inside the method.
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserRequestDto request)
        {
            // CHECK EXISTENCE:
            // Determine if this is a "bootstrap" scenario.
            var usersExist = await _context.Users.AnyAsync();

            if (usersExist)
            {
                // ENFORCE SECURITY:
                // Since users exist, we must ensure the caller has the right permission.
                var requirement = new HasPermissionRequirement("user.create");
                var authorizationResult = await _authorizationService.AuthorizeAsync(User, null, requirement);

                if (!authorizationResult.Succeeded)
                {
                    // CHALLENGE:
                    // If not authenticated -> 401 (Challenge).
                    // If authenticated but no permission -> 403 (Forbid).
                    return User.Identity?.IsAuthenticated == true ? Forbid() : Challenge();
                }
            }

            // EXECUTION:
            try
            {
                var newUserDto = await _userService.RegisterUserAsync(request);
                return CreatedAtAction(nameof(GetUserById), new { id = newUserDto.Id }, newUserDto);
            }
            catch (ValidationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Updates the profile details of the currently authenticated user.
        /// </summary>
        /// <param name="request">The profile update data.</param>
        /// <returns>The updated user profile.</returns>
        [HttpPut("me")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateCurrentUserProfile([FromBody] UpdateProfileRequestDto request)
        {
            // IDENTITY: Extract ID from JWT "sub" claim.
            var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            try
            {
                var updatedUser = await _userService.UpdateProfileAsync(userId, request);
                return Ok(updatedUser);
            }
            catch (ValidationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (KeyNotFoundException)
            {
                // Should be rare for "me" unless the user was deleted mid-session.
                return NotFound(new { message = "User not found." });
            }
        }

        /// <summary>
        /// Changes the password for the currently authenticated user.
        /// </summary>
        /// <param name="request">The password change request containing old and new passwords.</param>
        /// <returns>No Content if successful.</returns>
        [HttpPost("me/change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ChangeCurrentUserPassword([FromBody] ChangePasswordRequestDto request)
        {
            var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized();
            }

            var success = await _userService.ChangePasswordAsync(userId, request);
            if (!success)
            {
                return BadRequest(new { message = "The current password provided is incorrect." });
            }
            return NoContent();
        }

        /// <summary>
        /// Lists system users in a paginated format.
        /// </summary>
        /// <param name="queryParams">Pagination and filtering parameters.</param>
        /// <returns>A paginated list of users.</returns>
        [HttpGet]
        [HasPermission("user.read")] // PERMISSION: Requires 'user.read'
        [ProducesResponseType(typeof(PagedResult<UserDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllUsers([FromQuery] QueryParameters queryParams)
        {
            var pagedResult = await _userService.GetAllUsersAsync(queryParams);
            return Ok(pagedResult);
        }

        /// <summary>
        /// Retrieves a specific user by their unique identifier.
        /// </summary>
        /// <param name="id">The GUID of the user.</param>
        /// <returns>The user details.</returns>
        [HttpGet("{id:guid}", Name = "GetUserById")]
        [HasPermission("user.read")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        /// <summary>
        /// Administrative update of a specific user's details (e.g., roles, status).
        /// </summary>
        /// <param name="id">The user ID.</param>
        /// <param name="request">The update data.</param>
        /// <returns>The updated user.</returns>
        [HttpPut("{id:guid}")]
        [HasPermission("user.update")] // PERMISSION: Requires 'user.update'
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequestDto request)
        {
            try
            {
                var updatedUser = await _userService.UpdateUserAsync(id, request);
                return Ok(updatedUser);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ValidationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Deletes (or soft-deletes) a user from the system.
        /// </summary>
        /// <param name="id">The user ID.</param>
        /// <returns>No Content if successful.</returns>
        [HttpDelete("{id:guid}")]
        [HasPermission("user.delete")] // PERMISSION: Requires 'user.delete'
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var success = await _userService.DeleteUserAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "User not found." });
                }
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                // e.g. Cannot delete the last admin
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
