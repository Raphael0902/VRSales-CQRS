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
using StorIA.Core.Application.Features.Procurement.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Infrastructure.Handlers.Procurement.Queries;
using Xunit;

namespace StorIA.Infrastructure.Tests.Procurement;

public class GetPurchaseOrderHistoryQueryHandlerTests
{
    private readonly Mock<IAggregateRepository<PurchaseOrder>> _mockRepository;
    private readonly GetPurchaseOrderHistoryQueryHandler _handler;

    public GetPurchaseOrderHistoryQueryHandlerTests()
    {
        _mockRepository = new Mock<IAggregateRepository<PurchaseOrder>>();
        _handler = new GetPurchaseOrderHistoryQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_Should_ReturnEventHistory()
    {
        // Arrange
        var purchaseOrderId = Guid.NewGuid();
        var events = new List<IDomainEvent> { new Core.Domain.Events.Procurement.PurchaseOrderCreated_v1(purchaseOrderId, Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, new List<PurchaseOrderLineItem>()) };
        _mockRepository.Setup(r => r.GetEventHistoryAsync(purchaseOrderId)).ReturnsAsync(events);
        var query = new GetPurchaseOrderHistoryQuery(purchaseOrderId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        _mockRepository.Verify(r => r.GetEventHistoryAsync(purchaseOrderId), Times.Once);
    }
}
