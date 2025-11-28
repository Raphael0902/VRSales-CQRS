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
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.Losses.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Handlers.Losses;
using Xunit;

namespace StorIA.Infrastructure.Tests.Handlers.Losses;

public class ReportLossCommandHandlerTests
{
    private readonly Mock<IAggregateRepository<Loss>> _eventStoreMock;
    private readonly ReportLossCommandHandler _handler;

    public ReportLossCommandHandlerTests()
    {
        _eventStoreMock = new Mock<IAggregateRepository<Loss>>();
        _handler = new ReportLossCommandHandler(_eventStoreMock.Object);
    }

    [Fact]
    public async Task Handle_Should_CreateLossAndAppendToStream()
    {
        // Arrange
        var command = new ReportLossCommand(
            Guid.NewGuid(),
            "Test Loss",
            100.0m,
            DateTime.UtcNow,
            Guid.NewGuid()
        );

        // Act
        var lossId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        lossId.Should().NotBeEmpty();
        _eventStoreMock.Verify(
            x => x.SaveAsync(It.Is<Loss>(l => l.Id == lossId)),
            Times.Once
        );
    }
}
