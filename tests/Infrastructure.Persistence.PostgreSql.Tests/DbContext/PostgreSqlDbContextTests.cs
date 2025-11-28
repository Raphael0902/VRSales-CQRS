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
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.PostgreSql.Tests.Attributes;
using StorIA.Infrastructure.Persistence.PostgreSql.Tests.Fixtures;
using Xunit;

namespace StorIA.Infrastructure.Persistence.PostgreSql.Tests.DbContext;

[Collection("Database Collection")]
public class PostgreSqlDbContextTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;
    private readonly Mock<IUserResolverService> _userResolverServiceMock;

    public PostgreSqlDbContextTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        _userResolverServiceMock = new Mock<IUserResolverService>();
        _userResolverServiceMock.Setup(s => s.GetTenantId()).Returns(Guid.NewGuid());
    }

    private PostgreSqlDbContext CreateContext(EncryptableEntityInterceptor? interceptor = null)
    {
        var options = new DbContextOptionsBuilder<PostgreSqlDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;
        return new PostgreSqlDbContext(options, _userResolverServiceMock.Object, interceptor!);
    }

    [DockerFact]
    public async Task CanConnect_To_Database_Should_Return_True()
    {
        // Arrange
        await using var context = CreateContext();

        // Act
        var canConnect = await context.Database.CanConnectAsync();

        // Assert
        canConnect.Should().BeTrue();
    }

    [DockerFact]
    public async Task CrudOperations_Should_Work_Correctly()
    {
        // Arrange
        var itemId = Guid.NewGuid();
        var tenantId = _userResolverServiceMock.Object.GetTenantId();
        var initialName = "Test Item";
        var updatedName = "Updated Test Item";
        var sku = "TST-001";

        // --- CREATE ---
        await using (var context = CreateContext())
        {
            var newItem = new Item(itemId, tenantId, initialName, sku, 10);
            context.Items.Add(newItem);
            await context.SaveChangesAsync();
        }

        // --- READ ---
        await using (var context = CreateContext())
        {
            var item = await context.Items.FindAsync(itemId);
            item.Should().NotBeNull();
            item!.Name.Should().Be(initialName);
            item.Sku.Should().Be(sku);
            item.TenantId.Should().Be(tenantId);
        }

        // --- UPDATE ---
        await using (var context = CreateContext())
        {
            var itemToUpdate = await context.Items.FindAsync(itemId);
            itemToUpdate.Should().NotBeNull();
            itemToUpdate!.UpdateName(updatedName);
            await context.SaveChangesAsync();
        }

        // Verify Update
        await using (var context = CreateContext())
        {
            var updatedItem = await context.Items.FindAsync(itemId);
            updatedItem.Should().NotBeNull();
            updatedItem!.Name.Should().Be(updatedName);
        }

        // --- DELETE ---
        await using (var context = CreateContext())
        {
            var itemToDelete = await context.Items.FindAsync(itemId);
            itemToDelete.Should().NotBeNull();
            itemToDelete!.Delete();
            await context.SaveChangesAsync();
        }

        // Verify Delete (Soft Delete)
        await using (var context = CreateContext())
        {
            var deletedItem = await context.Items.FindAsync(itemId);
            deletedItem.Should().NotBeNull();
            deletedItem!.IsDeleted.Should().BeTrue();
        }
    }

    [DockerFact]
    public async Task SaveChangesAsync_Should_Invoke_EncryptableEntityInterceptor()
    {
        // Arrange
        var interceptorMock = new Mock<EncryptableEntityInterceptor>(null, null);
        interceptorMock
            .Setup(i => i.SavingChangesAsync(
                It.IsAny<DbContextEventData>(),
                It.IsAny<InterceptionResult<int>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InterceptionResult<int>());

        await using var context = CreateContext(interceptorMock.Object);

        var newItem = new Item(Guid.NewGuid(), _userResolverServiceMock.Object.GetTenantId(), "Interceptor Test", "INT-001", 5);
        context.Items.Add(newItem);

        // Act
        await context.SaveChangesAsync();

        // Assert
        interceptorMock.Verify(i => i.SavingChangesAsync(
            It.IsAny<DbContextEventData>(),
            It.IsAny<InterceptionResult<int>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}

[CollectionDefinition("Database Collection")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    // This class has no code, and is never created. Its purpose is simply
    // to be the place to apply [CollectionDefinition] and all the
    // ICollectionFixture<> interfaces.
}
