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
namespace StorIA.Core.Domain.Enums
{
    /// <summary>
    /// Defines the data type of a dynamic attribute or field definition.
    /// </summary>
    public enum AttributeType
    {
        /// <summary>
        /// A string of text.
        /// </summary>
        Text = 1,

        /// <summary>
        /// A numeric value (integer or decimal).
        /// </summary>
        Number = 2,

        /// <summary>
        /// A date or timestamp value.
        /// </summary>
        Date = 3,

        /// <summary>
        /// A logical true/false value.
        /// </summary>
        Boolean = 4
    }
}
