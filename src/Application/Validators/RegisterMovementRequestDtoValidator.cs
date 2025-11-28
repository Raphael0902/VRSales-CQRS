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
    /// Validator for the <see cref="RegisterMovementRequestDto"/>.
    /// </summary>
    public class RegisterMovementRequestDtoValidator : AbstractValidator<RegisterMovementRequestDto>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RegisterMovementRequestDtoValidator"/> class,
        /// defining the validation rules for registering an inventory movement.
        /// </summary>
        public RegisterMovementRequestDtoValidator()
        {
            // Rule for the item's unique identifier.
            RuleFor(x => x.ItemId)
                .NotEmpty().WithMessage("The item ID is required.");

            // Rule for the user's unique identifier who is performing the action.
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("The user ID is required.");

            // Rule for the quantity of items being moved.
            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("The quantity must be a positive value.");

            // Rule for any additional observations or notes.
            RuleFor(x => x.Observations)
                .MaximumLength(1000).WithMessage("Observations cannot exceed 1000 characters.");
        }
    }
}
