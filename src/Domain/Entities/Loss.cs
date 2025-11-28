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
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Losses;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Represents a reported inventory or financial loss.
/// </summary>
/// <remarks>
/// Aggregate Root for loss prevention workflows.
/// </remarks>
public class Loss : AggregateRoot
{
    /// <summary>
    /// Identifier of the tenant.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Description of the incident.
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// Estimated financial impact.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Date the loss occurred.
    /// </summary>
    public DateTime DateOfLoss { get; private set; }

    /// <summary>
    /// Foreign key referencing the reporter.
    /// </summary>
    public Guid ReportedBy { get; private set; }

    /// <summary>
    /// Current status of the loss report.
    /// </summary>
    public LossStatus Status { get; private set; }

    /// <summary>
    /// Required for ORM.
    /// </summary>
    public Loss() { }

    /// <summary>
    /// Reports a new loss.
    /// </summary>
    public static Loss Report(
        Guid tenantId,
        string description,
        decimal amount,
        DateTime dateOfLoss,
        Guid reportedBy)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty.", nameof(description));
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.", nameof(amount));

        var loss = new Loss();
        var id = Guid.NewGuid();

        loss.ApplyChange(new LossReported_v1(
            id,
            tenantId,
            description,
            amount,
            dateOfLoss,
            reportedBy
        ));

        return loss;
    }

    /// <summary>
    /// Starts an investigation.
    /// </summary>
    public void StartInvestigation(Guid investigatorId, string initialNotes)
    {
        if (Status != LossStatus.Reported)
            throw new InvalidOperationException("Investigation can only be started for a reported loss.");

        ApplyChange(new LossInvestigationStarted_v1(
            Id,
            investigatorId,
            DateTime.UtcNow,
            initialNotes
        ));
    }

    /// <summary>
    /// Validates the loss.
    /// </summary>
    public void Validate(Guid validatorId, string justification)
    {
        if (Status != LossStatus.Investigating)
            throw new InvalidOperationException("Only a loss under investigation can be validated.");

        ApplyChange(new LossValidated_v1(
            Id,
            validatorId,
            DateTime.UtcNow,
            justification
        ));
    }

    /// <inheritdoc />
    protected override void When(IDomainEvent @event)
    {
        switch (@event)
        {
            case LossReported_v1 e:
                Id = e.AggregateId;
                TenantId = e.TenantId;
                Description = e.Description;
                Amount = e.Amount;
                DateOfLoss = e.DateOfLoss;
                ReportedBy = e.ReportedBy;
                Status = LossStatus.Reported;
                break;

            case LossInvestigationStarted_v1:
                Status = LossStatus.Investigating;
                break;

            case LossValidated_v1:
                Status = LossStatus.Validated;
                break;
        }
    }

    /// <inheritdoc />
    public override Snapshot? CreateSnapshot() => null;

    /// <inheritdoc />
    public override void RestoreFromSnapshot(Snapshot? snapshot) { }
}
