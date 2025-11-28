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

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces.Actions;

namespace StorIA.Infrastructure.Actions
{
    /// <summary>
    /// A simulation of a task management integration service.
    /// Represents the capability to create tasks in an external system (e.g., Jira, Trello).
    /// </summary>
    public class TaskCreator : ITaskCreator
    {
        private readonly ILogger<TaskCreator> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskCreator"/>.
        /// </summary>
        public TaskCreator(ILogger<TaskCreator> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Simulates creating a task by logging the request.
        /// </summary>
        /// <param name="title">Task title.</param>
        /// <param name="description">Task description.</param>
        /// <param name="assigneeId">ID of the user assigned to the task.</param>
        public Task CreateTaskAsync(string title, string description, Guid assigneeId)
        {
            _logger.LogInformation("--- MOCK TASK CREATED ---");
            _logger.LogInformation("Title: {Title}", title);
            _logger.LogInformation("Description: {Description}", description);
            _logger.LogInformation("Assignee ID: {AssigneeId}", assigneeId);
            _logger.LogInformation("-------------------------");

            return Task.CompletedTask;
        }
    }
}
