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
using System.Linq;
using FluentAssertions;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events.Losses;
using Xunit;

namespace StorIA.Core.Domain.Tests.Entities;

public class LossTests
{
    [Fact]
    public void Report_Should_CreateLossAndRaiseLossReportedEvent()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var description = "Test Loss";
        var amount = 100.0m;
        var dateOfLoss = DateTime.UtcNow;
        var reportedBy = Guid.NewGuid();

        // Act
        var loss = Loss.Report(tenantId, description, amount, dateOfLoss, reportedBy);

        // Assert
        loss.TenantId.Should().Be(tenantId);
        loss.Description.Should().Be(description);
        loss.Amount.Should().Be(amount);
        loss.DateOfLoss.Should().Be(dateOfLoss);
        loss.ReportedBy.Should().Be(reportedBy);
        loss.Status.Should().Be(LossStatus.Reported);

        var @event = loss.GetUncommittedEvents().FirstOrDefault().Should().BeOfType<LossReported_v1>().Subject;
        @event.AggregateId.Should().Be(loss.Id);
        @event.TenantId.Should().Be(tenantId);
        @event.Description.Should().Be(description);
        @event.Amount.Should().Be(amount);
        @event.DateOfLoss.Should().Be(dateOfLoss);
        @event.ReportedBy.Should().Be(reportedBy);
    }

    [Fact]
    public void Validate_Should_UpdateStatusAndRaiseLossValidatedEvent()
    {
        // Arrange
        var loss = Loss.Report(Guid.NewGuid(), "Test", 100, DateTime.UtcNow, Guid.NewGuid());
        loss.StartInvestigation(Guid.NewGuid(), "Initial notes");
        var validatorId = Guid.NewGuid();
        var justification = "Valid loss";

        // Act
        loss.Validate(validatorId, justification);

        // Assert
        loss.Status.Should().Be(LossStatus.Validated);
        var @event = loss.GetUncommittedEvents().LastOrDefault().Should().BeOfType<LossValidated_v1>().Subject;
        @event.AggregateId.Should().Be(loss.Id);
        @event.ValidatorId.Should().Be(validatorId);
        @event.Justification.Should().Be(justification);
    }
}
