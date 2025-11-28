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
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

using AutoMapper;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Implements the service for managing roles and permissions.
    /// </summary>
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserResolverService _userResolverService;

        public RoleService(IUnitOfWork unitOfWork, IMapper mapper, IUserResolverService userResolverService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userResolverService = userResolverService;
        }

        public async Task<RoleDto> CreateRoleAsync(CreateRoleRequestDto request)
        {
            var tenantId = _userResolverService.GetTenantId();
            var role = new Role(tenantId, request.Name);

            await _unitOfWork.Roles.AddAsync(role);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<RoleDto>(role);
        }

        public async Task AssignPermissionsToRoleAsync(AssignPermissionsToRoleRequestDto request)
        {
            var role = await _unitOfWork.Roles.GetByIdWithPermissionsAsync(request.RoleId);
            if (role == null)
            {
                throw new ValidationException("Role not found.");
            }

            if (role.IsImmutable)
            {
                throw new ValidationException("Immutable roles cannot be modified.");
            }

            // This approach replaces all existing permissions for simplicity.
            role.Permissions.Clear();

            // In a real-world scenario, you would also validate that each permissionId in the request exists.
            foreach (var permissionId in request.PermissionIds.Distinct())
            {
                role.Permissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permissionId });
            }

            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            var roles = await _unitOfWork.Roles.GetAllAsync();
            return _mapper.Map<IEnumerable<RoleDto>>(roles);
        }

        public async Task<RoleDto> GetRoleByIdAsync(Guid id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);
            return _mapper.Map<RoleDto>(role);
        }

        public async Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync()
        {
            var permissions = await _unitOfWork.Permissions.GetAllAsync();
            return _mapper.Map<IEnumerable<PermissionDto>>(permissions);
        }
    }
}
