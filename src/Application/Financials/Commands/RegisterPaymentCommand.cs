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

namespace StorIA.Core.Application.Financials.Commands
{
    /// <summary>
    /// Represents a command to register a payment received against an invoice.
    /// </summary>
    /// <param name="InvoiceId">The ID of the invoice being paid.</param>
    /// <param name="AmountPaid">The amount of the payment received.</param>
    /// <param name="UserId">The ID of the user registering the payment.</param>
    /// <remarks>
    /// This command is a key part of the accounts receivable process. Its handler will
    /// update the status of the specified invoice (e.g., to "Paid" or "PartiallyPaid") and
    /// will typically trigger the creation of a corresponding journal entry to debit cash
    /// and credit accounts receivable.
    /// </remarks>
    public record RegisterPaymentCommand(
        Guid InvoiceId,
        decimal AmountPaid,
        Guid UserId
    ) : IRequest;
}
