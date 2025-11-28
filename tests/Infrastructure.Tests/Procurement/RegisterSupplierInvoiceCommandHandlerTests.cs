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
using StorIA.Core.Application.Features.Procurement.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Handlers.Procurement;
using Xunit;

namespace StorIA.Infrastructure.Tests.Procurement;

public class RegisterSupplierInvoiceCommandHandlerTests
{
    private readonly Mock<IAggregateRepository<SupplierInvoice>> _mockRepository;
    private readonly Mock<IUserResolverService> _mockUserResolver;
    private readonly RegisterSupplierInvoiceCommandHandler _handler;

    public RegisterSupplierInvoiceCommandHandlerTests()
    {
        _mockRepository = new Mock<IAggregateRepository<SupplierInvoice>>();
        _mockUserResolver = new Mock<IUserResolverService>();
        _handler = new RegisterSupplierInvoiceCommandHandler(_mockRepository.Object, _mockUserResolver.Object);
    }

    [Fact]
    public async Task Handle_Should_CreateAndSaveSupplierInvoice()
    {
        // Arrange
        var command = new RegisterSupplierInvoiceCommand(Guid.NewGuid(), Guid.NewGuid(), "INV-001", DateTime.UtcNow, DateTime.UtcNow.AddDays(30), 1000);
        _mockUserResolver.Setup(s => s.GetTenantId()).Returns(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        _mockRepository.Verify(r => r.SaveAsync(It.Is<SupplierInvoice>(si => si.Id == result)), Times.Once);
    }
}
