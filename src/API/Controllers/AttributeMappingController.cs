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

using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Features.AttributeMapping.Commands;

namespace StorIA.API.Controllers
{
    /// <summary>
    /// Controller for managing attribute mappings between external IdP claims and local user attributes.
    /// </summary>
    [ApiController]
    [Route("api/v1/attribute-mappings")]
    public class AttributeMappingController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="AttributeMappingController"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        public AttributeMappingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new attribute mapping rule.
        /// </summary>
        /// <param name="command">The command defining the mapping.</param>
        /// <returns>The ID of the created mapping.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateAttributeMapping([FromBody] CreateAttributeMappingCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(CreateAttributeMapping), new { id }, null);
        }
    }
}
