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
using System.Reflection;
using System.Text.Json;

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace StorIA.Infrastructure.Services;

/// <summary>
/// Service responsible for checking if a new version of the application is available via GitHub Releases.
/// </summary>
/// <remarks>
/// <para>
/// <b>Behavior:</b>
/// Checks the GitHub API for the latest release tag.
/// Caches the result for 1 hour to avoid API rate limits.
/// Logs a critical warning if an update is found.
/// </para>
/// </remarks>
public class UpdateCheckService
{
    private readonly ILogger<UpdateCheckService> _logger;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "UpdateStatus";

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCheckService"/>.
    /// </summary>
    public UpdateCheckService(
        ILogger<UpdateCheckService> logger,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _cache = cache;
    }

    /// <summary>
    /// Represents the result of an update check operation.
    /// </summary>
    public record UpdateStatus(string CurrentVersion, string LatestVersion, bool IsUpdateAvailable);

    /// <summary>
    /// Performs the update check or retrieves the cached status.
    /// </summary>
    /// <returns>An <see cref="UpdateStatus"/> containing version comparison details.</returns>
    public async Task<UpdateStatus> GetUpdateStatusAsync()
    {
        var status = await _cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1); // Cache for 1 hour
            _logger.LogInformation("Checking for application updates...");

            var currentVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "0.0.0";
            var latestVersion = "0.0.0";
            var isUpdateAvailable = false;

            try
            {
                var client = _httpClientFactory.CreateClient("GitHub");
                var response = await client.GetAsync("/repos/phkaiser13/Storia-LITE/releases");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(content);

                    Version? latestStableVersion = null;

                    foreach (var release in doc.RootElement.EnumerateArray())
                    {
                        if (release.GetProperty("prerelease").GetBoolean() || release.GetProperty("draft").GetBoolean())
                        {
                            continue;
                        }

                        var tagName = release.GetProperty("tag_name").GetString()?.TrimStart('v');
                        if (Version.TryParse(tagName, out var releaseVersion))
                        {
                            if (latestStableVersion == null || releaseVersion > latestStableVersion)
                            {
                                latestStableVersion = releaseVersion;
                            }
                        }
                    }

                    if (latestStableVersion != null)
                    {
                        latestVersion = latestStableVersion.ToString();
                        var current = new Version(currentVersion);
                        isUpdateAvailable = latestStableVersion > current;

                        if (isUpdateAvailable)
                        {
                            _logger.LogCritical(
                                "CRITICAL UPDATE: A new stable version of StorIA-LITE is available. Version: {LatestVersion}. Current Version: {CurrentVersion}. Please update the deployment immediately.",
                                latestVersion,
                                currentVersion);
                        }
                        else
                        {
                            _logger.LogInformation("Application is up to date. Current version: {CurrentVersion}", currentVersion);
                        }
                    }
                    else
                    {
                        _logger.LogInformation("No stable releases found.");
                    }
                }
                else
                {
                    _logger.LogWarning("Could not retrieve latest version from GitHub. Status code: {StatusCode}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while checking for updates.");
            }

            return new UpdateStatus(currentVersion, latestVersion, isUpdateAvailable);
        });

        return status ?? throw new InvalidOperationException("Failed to get or create update status from cache.");
    }
}
