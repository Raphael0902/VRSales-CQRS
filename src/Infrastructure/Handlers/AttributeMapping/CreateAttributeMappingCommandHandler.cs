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
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Features.AttributeMapping.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Infrastructure.Handlers.AttributeMapping
{
    /// <summary>
    /// Creates a mapping between an IdP claim and a user attribute.
    /// </summary>
    public class CreateAttributeMappingCommandHandler : IRequestHandler<CreateAttributeMappingCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAttributeMappingCommandHandler"/>.
        /// </summary>
        public CreateAttributeMappingCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Creates the attribute mapping.
        /// </summary>
        /// <returns>The ID of the created mapping.</returns>
        public async Task<Guid> Handle(CreateAttributeMappingCommand request, CancellationToken cancellationToken)
        {
            var attributeMapping = StorIA.Core.Domain.Entities.AttributeMapping.Create(
                request.IdentityProviderId,
                request.SourceClaim,
                request.TargetProperty
            );

            await _unitOfWork.AttributeMappings.AddAsync(attributeMapping);
            await _unitOfWork.CompleteAsync();

            return attributeMapping.Id;
        }
    }
}
