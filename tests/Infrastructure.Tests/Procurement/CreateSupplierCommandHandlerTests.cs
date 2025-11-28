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
using Moq;
using Xunit;
using StorIA.Core.Application.Features.Procurement.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Handlers.Procurement;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace StorIA.Infrastructure.Tests.Procurement;

public class CreateSupplierCommandHandlerTests
{
    private readonly Mock<IAggregateRepository<Supplier>> _mockRepository;
    private readonly Mock<IUserResolverService> _mockUserResolver;
    private readonly CreateSupplierCommandHandler _handler;

    public CreateSupplierCommandHandlerTests()
    {
        _mockRepository = new Mock<IAggregateRepository<Supplier>>();
        _mockUserResolver = new Mock<IUserResolverService>();
        _handler = new CreateSupplierCommandHandler(_mockRepository.Object, _mockUserResolver.Object);
    }

    [Fact]
    public async Task Handle_Should_CreateAndSaveSupplier()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var command = new CreateSupplierCommand(tenantId, "Test Supplier", "test@test.com", "Net 30");
        _mockUserResolver.Setup(s => s.GetTenantId()).Returns(tenantId);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _mockRepository.Verify(r => r.SaveAsync(It.Is<Supplier>(s => s.Id == result)), Times.Once);
    }
}
