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
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Infrastructure.Services;

namespace StorIA_Lite.Api.Controllers
{
    /// <summary>
    /// Provides system-level information and status checks.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This controller exposes public endpoints for checking the API version and update status.
    /// It is typically used by monitoring tools or client applications during startup.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class SystemController : ControllerBase
    {
        private readonly UpdateCheckService _updateCheckService;

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemController"/> class.
        /// </summary>
        /// <param name="updateCheckService">Service for checking application updates.</param>
        public SystemController(UpdateCheckService updateCheckService)
        {
            _updateCheckService = updateCheckService;
        }

        /// <summary>
        /// Retrieves the current version of the running API assembly.
        /// </summary>
        /// <returns>A JSON object containing the version string.</returns>
        [AllowAnonymous]
        [HttpGet("version")]
        [Produces("application/json")]
        public IActionResult GetVersion()
        {
            // REFLECTION:
            // Get the version from the assembly metadata.
            var assembly = typeof(SystemController).Assembly;
            var version = assembly.GetName().Version?.ToString() ?? "0.0.0";

            var apiVersion = new { Version = version };
            return Ok(apiVersion);
        }

        /// <summary>
        /// Checks if a newer version of the application is available.
        /// </summary>
        /// <returns>The update status details.</returns>
        [AllowAnonymous]
        [HttpGet("update-status")]
        [Produces("application/json")]
        public async Task<IActionResult> GetUpdateStatus()
        {
            var status = await _updateCheckService.GetUpdateStatusAsync();
            return Ok(status);
        }
    }
}
