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

namespace StorIA.Core.Application.Features.Procurement.Commands;

/// <summary>
/// Represents a command to approve a pending purchase order.
/// </summary>
/// <param name="PurchaseOrderId">The unique identifier of the purchase order to be approved.</param>
/// <remarks>
/// This command is part of the procurement workflow. After a purchase order is created, it may
/// require approval before it can be sent to the supplier. This command triggers that approval step.
/// The handler for this command will update the status of the purchase order to 'Approved'.
/// </remarks>
public record ApprovePurchaseOrderCommand(Guid PurchaseOrderId) : IRequest;
