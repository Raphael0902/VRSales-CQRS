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
using System.Collections.Generic;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a dynamic workflow definition based on the BPMN 2.0 standard.
    /// </summary>
    /// <remarks>
    /// Stores the XML definition of the process model, which is deployed to and executed by the
    /// embedded workflow engine (Zeebe).
    /// </remarks>
    public class Workflow : BaseEntity
    {
        /// <summary>
        /// Identifier of the tenant owning the workflow.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Human-readable name of the workflow process.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// The specific domain event that initiates this workflow (e.g., "OrderCreated").
        /// </summary>
        public string TriggerEvent { get; private set; }

        /// <summary>
        /// Indicates if the workflow is enabled for execution.
        /// </summary>
        public bool IsActive { get; private set; }

        /// <summary>
        /// The complete BPMN 2.0 XML process definition string.
        /// </summary>
        public string BpmnDefinition { get; private set; }

        /// <summary>
        /// The current deployed version number of this workflow process.
        /// </summary>
        public int DeployedVersion { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private Workflow()
        {
            Name = string.Empty;
            TriggerEvent = string.Empty;
            BpmnDefinition = string.Empty;
        }

        /// <summary>
        /// Creates a new workflow definition.
        /// </summary>
        public Workflow(Guid tenantId, string name, string triggerEvent, string bpmnDefinition, bool isActive = true)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Name = name;
            TriggerEvent = triggerEvent;
            BpmnDefinition = bpmnDefinition;
            IsActive = isActive;
        }

        /// <summary>
        /// Updates the workflow definition and increments the version.
        /// </summary>
        public void Update(string name, string triggerEvent, string bpmnDefinition, bool isActive)
        {
            Name = name;
            TriggerEvent = triggerEvent;
            BpmnDefinition = bpmnDefinition;
            IsActive = isActive;
            DeployedVersion++;
        }

        /// <summary>
        /// Marks the workflow as successfully deployed to the engine.
        /// </summary>
        public void MarkAsDeployed()
        {
            // This could be used to sync with the engine's version if needed
        }
    }
}
