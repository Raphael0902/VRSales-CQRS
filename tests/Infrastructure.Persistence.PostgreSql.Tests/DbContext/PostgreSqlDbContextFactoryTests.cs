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
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Xunit;

namespace StorIA.Infrastructure.Persistence.PostgreSql.Tests.DbContext;

public class PostgreSqlDbContextFactoryTests
{
    [Fact]
    public void CreateDbContext_Should_Return_PostgreSqlDbContext_Instance()
    {
        // Arrange
        var factory = new PostgreSqlDbContextFactory();

        // Act
        var context = factory.CreateDbContext(Array.Empty<string>());

        // Assert
        context.Should().NotBeNull();
        context.Should().BeOfType<PostgreSqlDbContext>();
    }

    [Fact]
    public void CreatedDbContext_Should_Be_Configured_For_PostgreSql()
    {
        // Arrange
        var factory = new PostgreSqlDbContextFactory();

        // Act
        using var context = factory.CreateDbContext(Array.Empty<string>());

        // Assert
        context.Database.ProviderName.Should().Be("Npgsql.EntityFrameworkCore.PostgreSQL");
    }
}
