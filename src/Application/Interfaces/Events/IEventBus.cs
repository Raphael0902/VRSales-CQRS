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
using System.Threading.Tasks;

using StorIA.Core.Domain.Events;

namespace StorIA.Core.Application.Interfaces.Events
{
    /// <summary>
    /// Defines a contract for a centralized event bus responsible for publishing
    /// domain events to be handled by various subscribers asynchronously.
    /// </summary>
    public interface IEventBus
    {
        /// <summary>
        /// Publishes an event or message to the bus.
        /// </summary>
        /// <param name="message">The event or message to publish.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task PublishAsync<T>(T message) where T : class;
    }
}
