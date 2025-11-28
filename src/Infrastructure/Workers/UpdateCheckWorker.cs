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

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.Infrastructure.Services;

namespace StorIA.Infrastructure.Workers;

public class UpdateCheckWorker : BackgroundService
{
    private readonly ILogger<UpdateCheckWorker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public UpdateCheckWorker(
        ILogger<UpdateCheckWorker> logger,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Update Check Worker starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var autoUpdateConfig = _configuration.GetSection("AutoUpdate");
            if (autoUpdateConfig.GetValue<bool>("Enabled"))
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var updateCheckService = scope.ServiceProvider.GetRequiredService<UpdateCheckService>();
                    await updateCheckService.GetUpdateStatusAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred in the Update Check Worker.");
                }
            }
            else
            {
                _logger.LogInformation("Auto-update check is disabled in configuration.");
            }

            // Check every 6 hours
            await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
        }

        _logger.LogInformation("Update Check Worker stopping.");
    }
}
