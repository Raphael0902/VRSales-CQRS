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

public class ApproveSupplierInvoiceCommandHandlerTests
{
    private readonly Mock<IAggregateRepository<SupplierInvoice>> _mockRepository;
    private readonly ApproveSupplierInvoiceCommandHandler _handler;

    public ApproveSupplierInvoiceCommandHandlerTests()
    {
        _mockRepository = new Mock<IAggregateRepository<SupplierInvoice>>();
        _handler = new ApproveSupplierInvoiceCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_Should_LoadApproveAndSaveSupplierInvoice()
    {
        // Arrange
        var invoiceId = Guid.NewGuid();
        var invoice = SupplierInvoice.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "INV-002", DateTime.UtcNow, DateTime.UtcNow.AddDays(30), 200);
        invoice.MarkEventsAsCommitted();

        _mockRepository.Setup(r => r.GetByIdAsync(invoiceId)).ReturnsAsync(invoice);

        SupplierInvoice? savedInvoice = null;
        _mockRepository.Setup(r => r.SaveAsync(It.IsAny<SupplierInvoice>()))
            .Callback<SupplierInvoice>(i => savedInvoice = i);

        var command = new ApproveSupplierInvoiceCommand(invoiceId);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockRepository.Verify(r => r.GetByIdAsync(invoiceId), Times.Once);
        _mockRepository.Verify(r => r.SaveAsync(It.IsAny<SupplierInvoice>()), Times.Once);

        Assert.NotNull(savedInvoice);
        Assert.Single(savedInvoice.GetUncommittedEvents());
        Assert.IsType<Core.Domain.Events.Procurement.SupplierInvoiceApproved_v1>(savedInvoice.GetUncommittedEvents().First());
    }
}
