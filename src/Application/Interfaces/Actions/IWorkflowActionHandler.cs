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

namespace StorIA.Core.Application.Interfaces.Actions
{
    /// <summary>
    /// Defines the contract for a handler that executes a specific type of workflow action.
    /// </summary>
    public interface IWorkflowActionHandler
    {
        /// <summary>
        /// Gets the unique type name of the action this handler can execute (e.g., "SendEmail", "CreateTask").
        /// This must match the `ActionType` stored in the WorkflowNode configuration.
        /// </summary>
        string ActionType { get; }

        /// <summary>
        /// Executes the workflow action.
        /// </summary>
        /// <param name="configurationJson">The JSON configuration specific to this action, stored in the WorkflowNode.</param>
        /// <param name="triggeringEvent">The domain event that triggered the workflow.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ExecuteAsync(string configurationJson, IDomainEvent triggeringEvent);
    }
}
