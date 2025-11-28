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
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Security;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// API controller for managing roles and permissions within the RBAC system.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This controller allows administrators to create roles, list permissions, and assign permissions to roles.
    /// Access is granularly controlled via specific permissions (e.g., 'role.create', 'role.read').
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _roleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RolesController"/> class.
        /// </summary>
        /// <param name="roleService">Service for role management logic.</param>
        public RolesController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        /// <summary>
        /// Creates a new role in the system.
        /// </summary>
        /// <param name="request">The role creation details.</param>
        /// <returns>The created role.</returns>
        [HttpPost]
        [HasPermission("role.create")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequestDto request)
        {
            var role = await _roleService.CreateRoleAsync(request);
            return CreatedAtAction(nameof(GetRoleById), new { id = role.Id }, role);
        }

        /// <summary>
        /// Retrieves all roles defined in the system.
        /// </summary>
        /// <returns>A list of roles.</returns>
        [HttpGet]
        [HasPermission("role.read")]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        /// <summary>
        /// Retrieves a specific role by its unique identifier.
        /// </summary>
        /// <param name="id">The role ID.</param>
        /// <returns>The role details.</returns>
        [HttpGet("{id}", Name = "GetRoleById")]
        [HasPermission("role.read")]
        public async Task<IActionResult> GetRoleById(Guid id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null) return NotFound();
            return Ok(role);
        }

        /// <summary>
        /// Assigns a set of permissions to a specific role.
        /// </summary>
        /// <param name="request">The assignment request containing the role ID and list of permissions.</param>
        /// <returns>No Content.</returns>
        [HttpPost("assign-permissions")]
        [HasPermission("role.assign_permissions")]
        public async Task<IActionResult> AssignPermissionsToRole([FromBody] AssignPermissionsToRoleRequestDto request)
        {
            await _roleService.AssignPermissionsToRoleAsync(request);
            return NoContent();
        }

        /// <summary>
        /// Lists all available permissions that can be assigned to roles.
        /// </summary>
        /// <returns>A list of system permissions.</returns>
        [HttpGet("permissions")]
        [HasPermission("permission.read")]
        public async Task<IActionResult> GetAllPermissions()
        {
            var permissions = await _roleService.GetAllPermissionsAsync();
            return Ok(permissions);
        }
    }
}
