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

using Microsoft.Extensions.Configuration;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Tenants.Commands;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Core.Application.Tenants.Handlers
{
    public class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, Guid>
    {
        private readonly IAggregateRepository<Tenant> _tenantRepository;
        private readonly IConfiguration _configuration;

        public CreateTenantCommandHandler(IAggregateRepository<Tenant> tenantRepository, IConfiguration configuration)
        {
            _tenantRepository = tenantRepository;
            _configuration = configuration;
        }

        public async Task<Guid> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
        {
            var homeRegion = _configuration["CURRENT_REGION"] ?? "default";
            var tenant = Tenant.Create(request.Name, homeRegion);
            await _tenantRepository.SaveAsync(tenant);
            return tenant.Id;
        }
    }
}
