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
using Xunit;

namespace StorIA.Infrastructure.Persistence.PostgreSql.Tests.DbContext;

public class PostgreSqlDbContextInMemoryTests
{
    private readonly Mock<IUserResolverService> _userResolverServiceMock;

    public PostgreSqlDbContextInMemoryTests()
    {
        _userResolverServiceMock = new Mock<IUserResolverService>();
        _userResolverServiceMock.Setup(s => s.GetTenantId()).Returns(Guid.NewGuid());
    }

    private PostgreSqlDbContext CreateContext(string dbName, EncryptableEntityInterceptor? interceptor = null)
    {
        var options = new DbContextOptionsBuilder<PostgreSqlDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new PostgreSqlDbContext(options, _userResolverServiceMock.Object, interceptor!);
    }

    [Fact]
    public async Task CrudOperations_Should_Work_Correctly_With_InMemoryProvider()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        var itemId = Guid.NewGuid();
        var tenantId = _userResolverServiceMock.Object.GetTenantId();
        var initialName = "Test Item";
        var updatedName = "Updated Test Item";
        var sku = "TST-001";

        // --- CREATE ---
        await using (var context = CreateContext(dbName))
        {
            var newItem = new Item(itemId, tenantId, initialName, sku, 10);
            context.Items.Add(newItem);
            await context.SaveChangesAsync();
        }

        // --- READ ---
        await using (var context = CreateContext(dbName))
        {
            var item = await context.Items.FindAsync(itemId);
            item.Should().NotBeNull();
            item!.Name.Should().Be(initialName);
            item.Sku.Should().Be(sku);
            item.TenantId.Should().Be(tenantId);
        }

        // --- UPDATE ---
        await using (var context = CreateContext(dbName))
        {
            var itemToUpdate = await context.Items.FindAsync(itemId);
            itemToUpdate.Should().NotBeNull();
            itemToUpdate!.UpdateName(updatedName);
            await context.SaveChangesAsync();
        }

        // Verify Update
        await using (var context = CreateContext(dbName))
        {
            var updatedItem = await context.Items.FindAsync(itemId);
            updatedItem.Should().NotBeNull();
            updatedItem!.Name.Should().Be(updatedName);
        }

        // --- DELETE ---
        await using (var context = CreateContext(dbName))
        {
            var itemToDelete = await context.Items.FindAsync(itemId);
            itemToDelete.Should().NotBeNull();
            itemToDelete!.Delete();
            await context.SaveChangesAsync();
        }

        // Verify Delete (Soft Delete)
        await using (var context = CreateContext(dbName))
        {
            var deletedItem = await context.Items.FindAsync(itemId);
            deletedItem.Should().NotBeNull();
            deletedItem!.IsDeleted.Should().BeTrue();
        }
    }

    [Fact]
    public async Task SaveChangesAsync_Should_Invoke_EncryptableEntityInterceptor_With_InMemoryProvider()
    {
        // Arrange
        var dbName = Guid.NewGuid().ToString();
        var interceptorMock = new Mock<EncryptableEntityInterceptor>(null, null);
        interceptorMock
            .Setup(i => i.SavingChangesAsync(
                It.IsAny<DbContextEventData>(),
                It.IsAny<InterceptionResult<int>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InterceptionResult<int>());

        await using var context = CreateContext(dbName, interceptorMock.Object);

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
