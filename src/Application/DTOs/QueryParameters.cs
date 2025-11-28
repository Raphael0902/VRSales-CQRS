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
namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Encapsulates common query parameters for API endpoints that support searching, sorting, and pagination.
    /// </summary>
    /// <remarks>
    /// This class provides a standardized way to handle list-based queries. API endpoints can accept
    /// this DTO (e.g., via [FromQuery]) to easily implement consistent pagination, searching, and sorting logic.
    /// It includes built-in constraints, such as a maximum page size, to promote API stability.
    /// </remarks>
    public class QueryParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 20;

        /// <summary>
        /// Gets or sets the page number to be returned. Defaults to 1.
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// Gets or sets the number of records per page. Defaults to 20, with a maximum of 100.
        /// </summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }

        /// <summary>
        /// Gets or sets the search term to be applied across searchable fields in the query.
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets the name of the field by which the results should be sorted.
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// Gets or sets the sort order. Valid values are "asc" (ascending) and "desc" (descending). Defaults to "asc".
        /// </summary>
        public string? SortOrder { get; set; } = "asc";
    }
}
