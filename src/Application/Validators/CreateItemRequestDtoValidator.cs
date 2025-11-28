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
using FluentValidation;

using StorIA.Core.Application.DTOs;

namespace StorIA.Core.Application.Validators
{
    /// <summary>
    /// Validator for the <see cref="CreateItemRequestDto"/>.
    /// </summary>
    public class CreateItemRequestDtoValidator : AbstractValidator<CreateItemRequestDto>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateItemRequestDtoValidator"/> class,
        /// defining the validation rules for creating a new item.
        /// </summary>
        public CreateItemRequestDtoValidator()
        {
            // Rule for the item's name.
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Item name is required.")
                .MaximumLength(200).WithMessage("Item name cannot exceed 200 characters.");

            // Rule for the item's Stock Keeping Unit (SKU).
            RuleFor(x => x.Sku)
                .NotEmpty().WithMessage("Item SKU is required.")
                .MaximumLength(50).WithMessage("SKU cannot exceed 50 characters.");
            // Note: SKU uniqueness validation is handled in the service layer, as it requires database access.

            // Rule for the item's stock quantity.
            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be a negative value.");

            // Validation for dynamic attributes is handled in the ItemService,
            // as it requires database access to check field definitions (e.g., IsRequired, ValidationRegex).
            //
        }
    }
}
