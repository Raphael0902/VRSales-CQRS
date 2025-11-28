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

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object for a customer.
    /// </summary>
    /// <remarks>
    /// This immutable record is used to transfer customer data throughout the application and to clients.
    /// It encapsulates the core information about a customer, including their identity, contact details, and status.
    /// </remarks>
    public record CustomerDto
    {
        /// <summary>Gets the unique identifier for the customer.</summary>
        public Guid Id { get; init; }

        /// <summary>Gets the identifier of the tenant that owns this customer record.</summary>
        public Guid TenantId { get; init; }

        /// <summary>Gets the full name of the customer.</summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>Gets the customer's tax identification number (e.g., EIN, VAT ID).</summary>
        public string TaxId { get; init; } = string.Empty;

        /// <summary>Gets the customer's billing address.</summary>
        public AddressDto BillingAddress { get; init; } = new AddressDto();

        /// <summary>Gets the customer's primary shipping address.</summary>
        public AddressDto ShippingAddress { get; init; } = new AddressDto();

        /// <summary>Gets a value indicating whether the customer account is active.</summary>
        public bool IsActive { get; init; }
    }

    /// <summary>
    /// Represents a reusable Data Transfer Object for a physical address.
    /// </summary>
    /// <remarks>This immutable record is used for addresses within other DTOs like <see cref="CustomerDto"/>.</remarks>
    public record AddressDto
    {
        /// <summary>Gets the street address.</summary>
        public string Street { get; init; } = string.Empty;

        /// <summary>Gets the city.</summary>
        public string City { get; init; } = string.Empty;

        /// <summary>Gets the state, province, or region.</summary>
        public string State { get; init; } = string.Empty;

        /// <summary>Gets the postal code (e.g., ZIP code).</summary>
        public string PostalCode { get; init; } = string.Empty;

        /// <summary>Gets the country.</summary>
        public string Country { get; init; } = string.Empty;
    }
}
