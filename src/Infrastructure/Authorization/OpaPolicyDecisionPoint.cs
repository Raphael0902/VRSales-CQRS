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

using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Authorization;

/// <summary>
/// An implementation of the Policy Decision Point that uses an external
/// Open Policy Agent (OPA) server to evaluate authorization requests.
/// </summary>
public class OpaPolicyDecisionPoint : IPolicyDecisionPoint
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OpaPolicyDecisionPoint> _logger;
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public OpaPolicyDecisionPoint(IHttpClientFactory httpClientFactory, ILogger<OpaPolicyDecisionPoint> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <summary>
    /// Evaluates the request by sending it to the OPA server's main decision endpoint.
    /// </summary>
    /// <param name="request">The authorization request object.</param>
    /// <returns>True if OPA's decision is 'allow', otherwise false.</returns>
    public async Task<bool> EvaluateAsync(object request)
    {
        var httpClient = _httpClientFactory.CreateClient("OPA");

        var opaRequest = new { input = request };

        try
        {
            var response = await httpClient.PostAsJsonAsync("/v1/data/storia/authz/allow", opaRequest, _jsonSerializerOptions);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("OPA server returned an error. Status: {StatusCode}, Content: {Content}", response.StatusCode, await response.Content.ReadAsStringAsync());
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<OpaDecisionResponse>();

            return result?.Result ?? false;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to connect to OPA server.");
            return false;
        }
    }

    private class OpaDecisionResponse
    {
        public bool Result { get; set; }
    }
}
