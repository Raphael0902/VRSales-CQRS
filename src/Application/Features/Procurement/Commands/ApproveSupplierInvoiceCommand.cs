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
/// Represents a command to approve a registered supplier invoice for payment.
/// </summary>
/// <param name="SupplierInvoiceId">The unique identifier of the supplier invoice to approve.</param>
/// <remarks>
/// This command is a key step in the accounts payable process. After an invoice has been
/// received and registered, it often requires an approval step before it can be scheduled
/// for payment. This command triggers that approval, typically changing the invoice's status.
/// </remarks>
public record ApproveSupplierInvoiceCommand(Guid SupplierInvoiceId) : IRequest;
