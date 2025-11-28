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
using MediatR;

namespace StorIA.Core.Domain.Events
{
    /// <summary>
    /// Defines the contract for a domain event within the system.
    /// </summary>
    /// <remarks>
    /// Domain events represent something meaningful that happened in the domain.
    /// They are immutable and are used for Event Sourcing and cross-module communication via MediatR.
    /// </remarks>
    public interface IDomainEvent : INotification
    {
        /// <summary>
        /// Gets the unique identifier of the event instance.
        /// </summary>
        Guid EventId { get; }

        /// <summary>
        /// Gets the unique identifier of the aggregate root that generated this event.
        /// </summary>
        Guid AggregateId { get; }

        /// <summary>
        /// Gets the UTC timestamp when the event occurred.
        /// </summary>
        DateTime OccurredOn { get; }
    }
}
