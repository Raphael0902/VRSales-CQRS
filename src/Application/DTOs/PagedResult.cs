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

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a generic container for the results of a paginated query.
    /// </summary>
    /// <typeparam name="T">The type of the items in the paged list.</typeparam>
    /// <remarks>
    /// This DTO is a standard way to return paginated data from API endpoints. It includes not only
    /// the data for the current page but also essential metadata, such as the total item count,
    /// page number, and page size, which allows clients to build robust pagination controls.
    /// </remarks>
    public class PagedResult<T>
    {
        /// <summary>Gets or sets the list of items for the current page.</summary>
        public IEnumerable<T> Items { get; set; }

        /// <summary>Gets or sets the total number of records across all pages.</summary>
        public int TotalCount { get; set; }

        /// <summary>Gets or sets the current page number (1-based).</summary>
        public int PageNumber { get; set; }

        /// <summary>Gets or sets the number of records per page.</summary>
        public int PageSize { get; set; }

        /// <summary>Gets the total number of pages available.</summary>
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

        /// <summary>Gets a value indicating whether there is a previous page.</summary>
        public bool HasPreviousPage => PageNumber > 1;

        /// <summary>Gets a value indicating whether there is a next page.</summary>
        public bool HasNextPage => PageNumber < TotalPages;

        /// <summary>
        /// Initializes a new instance of the <see cref="PagedResult{T}"/> class.
        /// </summary>
        /// <param name="items">The collection of items for the current page.</param>
        /// <param name="totalCount">The total count of items across all pages.</param>
        /// <param name="pageNumber">The current page number.</param>
        /// <param name="pageSize">The size of the page.</param>
        public PagedResult(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
        {
            Items = items;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
    }
}
