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

namespace StorIA.Core.Application.Sales.Commands
{
    public record CreateCustomerCommand(
        Guid TenantId,
        string Name,
        string TaxId,
        CreateCustomerCommand.AddressInfo BillingAddress,
        CreateCustomerCommand.AddressInfo ShippingAddress
    ) : IRequest<Guid>
    {
        public record AddressInfo(
            string Street,
            string City,
            string State,
            string PostalCode,
            string Country
        );
    }
}
