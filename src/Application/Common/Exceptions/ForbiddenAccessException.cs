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

namespace StorIA.Core.Application.Common.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when an authenticated user attempts to access a resource
    /// for which they do not have the necessary permissions. This corresponds to a 403 Forbidden HTTP status code.
    /// </summary>
    /// <remarks>
    /// This exception is distinct from <see cref="System.UnauthorizedAccessException"/>, which should be used
    /// when the user is not authenticated at all (i.e., anonymous). This exception implies that the user's
    /// identity is known, but their roles, permissions, or claims are insufficient for the requested action.
    /// It is typically thrown by the <see cref="Behaviours.AuthorizationBehaviour{TRequest, TResponse}"/>
    /// after a negative evaluation from the Policy Decision Point.
    /// </remarks>
    /// <threadsafety>
    /// This exception class is thread-safe.
    /// </threadsafety>
    public class ForbiddenAccessException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ForbiddenAccessException"/> class with a default message.
        /// </summary>
        public ForbiddenAccessException() : base("You do not have permission to access this resource.") { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ForbiddenAccessException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">
        /// The error message that explains the reason for the lack of permission.
        /// This message should be carefully crafted to avoid revealing sensitive information about the resource or security model.
        /// </param>
        public ForbiddenAccessException(string message) : base(message) { }
    }
}
