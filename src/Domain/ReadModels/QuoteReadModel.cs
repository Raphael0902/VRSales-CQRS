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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.ReadModels
{
    /// <summary>
    /// A denormalized read model representing a sales quote.
    /// </summary>
    [Table("QuoteReadModel")]
    public class QuoteReadModel
    {
        /// <summary>
        /// Gets or sets the unique identifier of the quote.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        public Guid TenantId { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the customer name.
        /// </summary>
        /// <remarks>Denormalized for efficient display.</remarks>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date the quote was issued.
        /// </summary>
        public DateTime IssueDate { get; set; }

        /// <summary>
        /// Gets or sets the expiration date of the quote.
        /// </summary>
        public DateTime ValidUntil { get; set; }

        /// <summary>
        /// Gets or sets the current status of the quote.
        /// </summary>
        public QuoteStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the total monetary amount of the quote.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the list of items included in this quote.
        /// </summary>
        public List<QuoteLineItemReadModel> LineItems { get; set; } = new();
    }
}
