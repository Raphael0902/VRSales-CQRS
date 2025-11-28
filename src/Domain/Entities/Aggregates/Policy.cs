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
using System.Text.Json;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities.Aggregates;

/// <summary>
/// Represents a versioned authorization policy (Rego).
/// </summary>
/// <remarks>
/// Aggregate Root for ABAC policy lifecycle management.
/// Supports draft/publish workflows and versioning.
/// </remarks>
public class Policy : AggregateRoot
{
    /// <summary>
    /// Identifier of the tenant.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Unique name of the policy.
    /// </summary>
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Human-readable description.
    /// </summary>
    public string Description { get; private set; } = null!;

    /// <summary>
    /// The raw Rego policy content.
    /// </summary>
    public string Content { get; private set; } = null!;

    /// <summary>
    /// The business version of the policy (distinct from aggregate version).
    /// </summary>
    public new int Version { get; private set; }

    /// <summary>
    /// Indicates if this policy version is currently active/published.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Private constructor for ORM.
    /// </summary>
    private Policy()
    {
        Name = string.Empty;
        Description = string.Empty;
        Content = string.Empty;
    }

    /// <summary>
    /// Creates a new policy in draft state.
    /// </summary>
    public static Policy Create(Guid tenantId, string name, string description, string content)
    {
        var policy = new Policy
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            Description = description,
            Content = content,
            Version = 1,
            IsActive = false, // Policies are not active by default, they must be published.
            CreatedAt = DateTime.UtcNow
        };

        return policy;
    }

    /// <summary>
    /// Updates the policy content and increments the version. Resets status to draft.
    /// </summary>
    public void Update(string newDescription, string newContent)
    {
        Description = newDescription;
        Content = newContent;
        Version++;
        IsActive = false; // A new version is not active until published.
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Publishes the current version of the policy.
    /// </summary>
    public void Publish()
    {
        if (!IsActive)
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Deactivates the policy.
    /// </summary>
    public void Deactivate()
    {
        if (IsActive)
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <inheritdoc />
    protected override void When(IDomainEvent @event)
    {
    }

    /// <inheritdoc />
    public override Snapshot? CreateSnapshot()
    {
        var state = JsonSerializer.Serialize(new { Name, Description, Content, IsActive });
        return new PolicySnapshot(Id, Version, state);
    }

    /// <inheritdoc />
    public override void RestoreFromSnapshot(Snapshot? snapshot)
    {
        if (snapshot is PolicySnapshot policySnapshot)
        {
            var state = JsonSerializer.Deserialize<JsonElement>(policySnapshot.State);
            Name = state.GetProperty("Name").GetString() ?? string.Empty;
            Description = state.GetProperty("Description").GetString() ?? string.Empty;
            Content = state.GetProperty("Content").GetString() ?? string.Empty;
            IsActive = state.GetProperty("IsActive").GetBoolean();
            Version = policySnapshot.Version;
        }
    }
}

/// <summary>
/// Snapshot implementation for the Policy aggregate.
/// </summary>
public class PolicySnapshot : Snapshot
{
    public PolicySnapshot(Guid aggregateId, int version, string state)
        : base(aggregateId, version, state)
    {
    }
}
