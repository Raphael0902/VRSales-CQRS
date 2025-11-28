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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing a customer entity.
    /// </summary>
    /// <remarks>
    /// Optimized for customer listing and detail views. Includes flattened address fields for simpler querying.
    /// </remarks>
    [Table("CustomerReadModel")]
    public class CustomerReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the customer.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the customer's full name or company name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the tax identification number (e.g., SSN, EIN, CNPJ).
        /// </summary>
        public string TaxId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the customer is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the billing street address.
        /// </summary>
        public string BillingStreet { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the billing city.
        /// </summary>
        public string BillingCity { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the billing state or region.
        /// </summary>
        public string BillingState { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the billing postal code.
        /// </summary>
        public string BillingPostalCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the billing country.
        /// </summary>
        public string BillingCountry { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the shipping street address.
        /// </summary>
        public string ShippingStreet { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the shipping city.
        /// </summary>
        public string ShippingCity { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the shipping state or region.
        /// </summary>
        public string ShippingState { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the shipping postal code.
        /// </summary>
        public string ShippingPostalCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the shipping country.
        /// </summary>
        public string ShippingCountry { get; set; } = string.Empty;
    }
}
