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
using System.Linq;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// A base class for implementing Value Objects.
    /// </summary>
    /// <remarks>
    /// Value Objects are immutable and are defined by their properties (structural equality) rather than a unique identity.
    /// Two Value Objects are considered equal if all their components are equal.
    /// </remarks>
    public abstract class ValueObject
    {
        /// <summary>
        /// Determines equality between two Value Objects.
        /// </summary>
        protected static bool EqualOperator(ValueObject? left, ValueObject? right)
        {
            if (left is null)
            {
                return right is null;
            }
            return left.Equals(right);
        }

        /// <summary>
        /// Determines inequality between two Value Objects.
        /// </summary>
        protected static bool NotEqualOperator(ValueObject left, ValueObject right)
        {
            return !(EqualOperator(left, right));
        }

        /// <summary>
        /// Gets the components that define the value object's equality.
        /// </summary>
        /// <remarks>
        /// Concrete classes must implement this to return all properties that contribute to equality.
        /// </remarks>
        /// <returns>An enumerable of objects representing the components.</returns>
        protected abstract IEnumerable<object> GetEqualityComponents();

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (obj == null || obj.GetType() != GetType())
            {
                return false;
            }

            var other = (ValueObject)obj;
            return this.GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return GetEqualityComponents()
                .Select(x => x != null ? x.GetHashCode() : 0)
                .Aggregate((x, y) => x ^ y);
        }

        /// <summary>
        /// Equality operator.
        /// </summary>
        public static bool operator ==(ValueObject? one, ValueObject? two)
        {
            return EqualOperator(one, two);
        }

        /// <summary>
        /// Inequality operator.
        /// </summary>
        public static bool operator !=(ValueObject? one, ValueObject? two)
        {
            return !EqualOperator(one, two);
        }
    }
}
