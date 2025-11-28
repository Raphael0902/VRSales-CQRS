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

namespace StorIA.Core.Application.Common.Interfaces;

/// <summary>
/// Defines the contract for a Policy Decision Point (PDP), the core component of an
/// Attribute-Based Access Control (ABAC) system.
/// </summary>
/// <remarks>
/// The PDP is the engine responsible for evaluating authorization policies. It takes a structured
/// input object representing an access request (often containing the subject, action, resource,
/// and context) and returns a simple 'Permit' or 'Deny' decision.
///
/// This interface abstracts the underlying policy engine (e.g., Open Policy Agent, a custom
/// in-memory engine, etc.), allowing the application's authorization logic
/// (<see cref="Behaviours.AuthorizationBehaviour{TRequest, TResponse}"/>) to remain decoupled
/// from the specific implementation details of the policy evaluation.
/// </remarks>
public interface IPolicyDecisionPoint
{
    /// <summary>
    /// Asynchronously evaluates an authorization request against the configured policies.
    /// </summary>
    /// <param name="request">
    /// An object representing the authorization request. This object will be serialized and sent
    /// to the policy engine as input. It must contain all the necessary attributes for the policy
    /// to make a decision (e.g., user roles, resource ownership, request time).
    /// Pre-condition: Must not be null.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous evaluation operation.
    /// The task result is a boolean: <c>true</c> if the request is permitted by the policy,
    /// and <c>false</c> if it is denied.
    /// </returns>
    /// <performance>
    /// The performance of this method is critical to the application's overall response time.
    /// Implementations should be highly optimized. If the PDP is a remote service, this method
    /// will involve a network call, and strategies like caching or local policy replication
    /// should be considered to minimize latency.
    /// </performance>
    Task<bool> EvaluateAsync(object request);
}
