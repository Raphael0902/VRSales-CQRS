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
    /// Legacy entity representing a workflow node.
    /// </summary>
    /// <remarks>
    /// <b>Obsolete:</b> The system has migrated to BPMN 2.0-based workflows.
    /// This entity is maintained for backward compatibility during data migration.
    /// </remarks>
    [Obsolete("This entity is obsolete and will be removed in future versions. Use BPMN 2.0 definitions instead.")]
    public class WorkflowNode : BaseEntity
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
        /// Discriminator for the node type (Action, Condition, etc).
        /// </summary>
        public string NodeType { get; private set; } = null!;

        /// <summary>
        /// JSON payload configuring the node's behavior.
        /// </summary>
        public string ConfigurationJson { get; private set; } = null!;

        /// <summary>
        /// ID of the predecessor node in the execution graph.
        /// </summary>
        public Guid? ParentNodeId { get; private set; }

        /// <summary>
        /// Condition outcome required from the parent node to traverse this edge.
        /// </summary>
        public string? ParentOutcome { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private WorkflowNode() { }

        /// <summary>
        /// Creates a legacy workflow node.
        /// </summary>
        public WorkflowNode(
            Guid workflowId,
            string nodeType,
            string configurationJson,
            Guid? parentNodeId = null,
            string? parentOutcome = null)
        {
            Id = Guid.NewGuid();
            WorkflowId = workflowId;
            NodeType = nodeType;
            ConfigurationJson = configurationJson;
            ParentNodeId = parentNodeId;
            ParentOutcome = parentOutcome;
        }
    }
}
