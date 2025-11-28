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

namespace StorIA.Infrastructure.Tests.Procurement;

public class ApprovePurchaseOrderCommandHandlerTests
{
    private readonly Mock<IAggregateRepository<PurchaseOrder>> _mockRepository;
    private readonly ApprovePurchaseOrderCommandHandler _handler;

    public ApprovePurchaseOrderCommandHandlerTests()
    {
        _mockRepository = new Mock<IAggregateRepository<PurchaseOrder>>();
        _handler = new ApprovePurchaseOrderCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_Should_LoadApproveAndSavePurchaseOrder()
    {
        // Arrange
        var purchaseOrderId = Guid.NewGuid();
        // Use a real aggregate instance to test the actual business logic
        var purchaseOrder = PurchaseOrder.Create(Guid.NewGuid(), Guid.NewGuid(), new List<PurchaseOrderLineItem> { new(Guid.NewGuid(), "Test", 1, 10) });
        purchaseOrder.MarkEventsAsCommitted(); // Clear the creation event

        _mockRepository.Setup(r => r.GetByIdAsync(purchaseOrderId)).ReturnsAsync(purchaseOrder);

        var command = new ApprovePurchaseOrderCommand(purchaseOrderId);

        PurchaseOrder? savedPurchaseOrder = null;
        _mockRepository.Setup(r => r.SaveAsync(It.IsAny<PurchaseOrder>()))
            .Callback<PurchaseOrder>(po => savedPurchaseOrder = po);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockRepository.Verify(r => r.GetByIdAsync(purchaseOrderId), Times.Once);
        _mockRepository.Verify(r => r.SaveAsync(It.IsAny<PurchaseOrder>()), Times.Once);

        Assert.NotNull(savedPurchaseOrder);
        Assert.Single(savedPurchaseOrder.GetUncommittedEvents());
        Assert.IsType<Core.Domain.Events.Procurement.PurchaseOrderApproved_v1>(savedPurchaseOrder.GetUncommittedEvents().First());
    }
}
