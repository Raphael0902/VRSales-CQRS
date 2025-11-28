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

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Legacy entity representing an executable step in a workflow.
    /// </summary>
    /// <remarks>
    /// <b>Obsolete:</b> Superseded by BPMN 2.0 service tasks.
    /// </remarks>
    [Obsolete("This entity is obsolete and will be removed in future versions. Use BPMN 2.0 definitions instead.")]
    public class WorkflowAction : BaseEntity
    {
        /// <summary>
        /// Foreign key to the parent workflow.
        /// </summary>
        public Guid WorkflowId { get; private set; }

        /// <summary>
        /// Navigation property to the workflow.
        /// </summary>
        public virtual Workflow Workflow { get; private set; } = null!;

        /// <summary>
        /// The type of action to perform (e.g., "SendEmail").
        /// </summary>
        public string ActionType { get; private set; } = null!;

        /// <summary>
        /// JSON configuration for the action handler.
        /// </summary>
        public string ConfigurationJson { get; private set; } = null!;

        /// <summary>
        /// Execution sequence index.
        /// </summary>
        public int Order { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private WorkflowAction() { }

        /// <summary>
        /// Creates a legacy workflow action.
        /// </summary>
        public WorkflowAction(Guid workflowId, string actionType, string configurationJson, int order)
        {
            Id = Guid.NewGuid();
            WorkflowId = workflowId;
            ActionType = actionType;
            ConfigurationJson = configurationJson;
            Order = order;
        }
    }
}
