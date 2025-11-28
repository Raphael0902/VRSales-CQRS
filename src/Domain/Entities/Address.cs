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
using System.Collections.Generic;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Value Object representing a physical address.
    /// </summary>
    public class Address : ValueObject
    {
        /// <summary>
        /// Street number and name.
        /// </summary>
        public string Street { get; private set; }

        /// <summary>
        /// City or locality.
        /// </summary>
        public string City { get; private set; }

        /// <summary>
        /// State, province, or region code.
        /// </summary>
        public string State { get; private set; }

        /// <summary>
        /// Postal or ZIP code.
        /// </summary>
        public string PostalCode { get; private set; }

        /// <summary>
        /// Country name or ISO code.
        /// </summary>
        public string Country { get; private set; }

        /// <summary>
        /// Private constructor for ORM.
        /// </summary>
        private Address()
        {
            Street = string.Empty;
            City = string.Empty;
            State = string.Empty;
            PostalCode = string.Empty;
            Country = string.Empty;
        }

        /// <summary>
        /// Creates a new address value object.
        /// </summary>
        public Address(string street, string city, string state, string postalCode, string country)
        {
            Street = street;
            City = city;
            State = state;
            PostalCode = postalCode;
            Country = country;
        }

        /// <inheritdoc />
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return State;
            yield return PostalCode;
            yield return Country;
        }
    }
}
