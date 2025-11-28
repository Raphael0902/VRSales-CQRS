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
using DotNet.Testcontainers.Configurations;
using Docker.DotNet;
using Xunit;

namespace StorIA.Infrastructure.Persistence.PostgreSql.Tests.Attributes;

public sealed class DockerFactAttribute : FactAttribute
{
    private static readonly Lazy<bool> IsDockerAvailableLazy = new Lazy<bool>(IsDockerAvailable);

    public DockerFactAttribute()
    {
        if (!IsDockerAvailableLazy.Value)
        {
            Skip = "Docker is not available. Skipping integration test.";
        }
    }

    private static bool IsDockerAvailable()
    {
        try
        {
            using IDockerClient client = new DockerClientConfiguration().CreateClient();
            // PingAsync will throw an exception if the Docker daemon is not accessible.
            client.System.PingAsync().GetAwaiter().GetResult();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
