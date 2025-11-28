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
    /// Validator for the <see cref="LoginRequestDto"/>.
    /// This class centralizes and enhances the expressiveness of the input data validation logic.
    /// </summary>
    public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LoginRequestDtoValidator"/> class,
        /// defining the validation rules for a user login request.
        /// </summary>
        public LoginRequestDtoValidator()
        {
            // Rule for the user's email address.
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("The Email field is required.")
                .EmailAddress().WithMessage("The provided email format is invalid.");

            // Rule for the user's password.
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("The Password field is required.");
        }
    }
}
