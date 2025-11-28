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
using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces.Actions
{
    /// <summary>
    /// Defines the contract for a service that creates tasks.
    /// </summary>
    public interface ITaskCreator
    {
        /// <summary>
        /// Creates a task asynchronously.
        /// </summary>
        /// <param name="title">The title of the task.</param>
        /// <param name="description">The description of the task.</param>
        /// <param name="assigneeId">The ID of the user to whom the task is assigned.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task CreateTaskAsync(string title, string description, Guid assigneeId);
    }
}
