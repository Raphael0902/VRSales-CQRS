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
using System.Linq.Expressions;
using Moq;
using StorIA.Core.Application.Features.Procurement.Queries;
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.ReadModels;
using StorIA.Infrastructure.Handlers.Procurement.Queries;
using Xunit;

namespace StorIA.Infrastructure.Tests.Procurement;

public class GetOpenPayablesQueryHandlerTests
{
    private readonly Mock<IReadModelRepository<SupplierInvoiceReadModel>> _mockRepository;
    private readonly GetOpenPayablesQueryHandler _handler;

    public GetOpenPayablesQueryHandlerTests()
    {
        _mockRepository = new Mock<IReadModelRepository<SupplierInvoiceReadModel>>();
        _handler = new GetOpenPayablesQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_Should_ReturnOpenPayables()
    {
        // Arrange
        var invoices = new List<SupplierInvoiceReadModel>
        {
            new() { Status = SupplierInvoiceStatus.Registered },
            new() { Status = SupplierInvoiceStatus.Paid },
            new() { Status = SupplierInvoiceStatus.PendingApproval }
        };
        _mockRepository.Setup(r => r.FindAsync(It.IsAny<Expression<Func<SupplierInvoiceReadModel, bool>>>()))
            .ReturnsAsync((Expression<Func<SupplierInvoiceReadModel, bool>> predicate) => invoices.Where(predicate.Compile()));

        var query = new GetOpenPayablesQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        _mockRepository.Verify(r => r.FindAsync(It.IsAny<Expression<Func<SupplierInvoiceReadModel, bool>>>()), Times.Once);
    }
}
