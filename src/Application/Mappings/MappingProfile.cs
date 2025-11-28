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
using System.Linq;

using AutoMapper;

using StorIA.Core.Application.Commands;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.DTOs.ReadModels;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Mappings
{
    /// <summary>
    /// Configures the mappings between domain entities and Data Transfer Objects (DTOs)
    /// using AutoMapper. This centralizes all object conversion logic.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- User Mappings ---
            CreateMap<User, UserDto>();
            CreateMap<UpdateProfileRequestDto, User>();

            // When registering a user, the TenantId is resolved and passed to the constructor.
            CreateMap<RegisterUserRequestDto, User>()
                .ConstructUsing((dto, ctx) =>
                {
                    var userResolver = (IUserResolverService)ctx.Items["userResolver"];
                    var tenantId = userResolver.GetTenantId();
                    return new User(dto.FullName, dto.Email, tenantId);
                });

            // --- Item Mappings ---
            CreateMap<UpdateItemRequestDto, Item>(); // This will be refactored later with an UpdateItemCommand

            // CQRS: Map DTO to Command for creating an item.
            CreateMap<CreateItemRequestDto, CreateItemCommand>()
                .ForMember(dest => dest.InitialQuantity, opt => opt.MapFrom(src => src.StockQuantity));

            // CQRS: Map the read model to the DTO for queries.
            CreateMap<ItemReadModel, ItemDto>();

            // This mapping from the domain entity to the DTO is kept for now.
            // It might be used by other parts of the system or during the write process.
            CreateMap<Item, ItemDto>()
                .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src =>
                    src.FieldValues.ToDictionary(
                        fv => fv.FieldDefinition.Name,
                        fv => (object)fv.Value // Cast to object
                    )
                ));

            // --- Movement Mappings ---
            CreateMap<MovementReadModel, MovementDto>();

            // --- Dynamic Entity & Field Mappings ---
            CreateMap<FieldDefinition, FieldDefinitionDto>();
            CreateMap<CreateFieldDefinitionRequestDto, FieldDefinition>();

            // --- Security Mappings (Roles & Permissions) ---
            CreateMap<Permission, PermissionDto>();
            CreateMap<Role, RoleDto>()
                .ForMember(dest => dest.Permissions, opt => opt.MapFrom(src =>
                    src.Permissions.Select(p => p.Permission.Name).ToList()
                ));
        }
    }
}
