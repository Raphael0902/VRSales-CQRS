/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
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
using System.Linq;
using System.Threading.Tasks;

using Nest;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Search.Elasticsearch
{
    /// <summary>
    /// Provides a generic Elasticsearch implementation for the application's search requirements.
    /// This repository handles the lifecycle of searchable documents (Index, Delete) and
    /// performs full-text queries.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the document entity. Must be a class.
    /// The Elasticsearch index used is determined by the NEST client's connection settings
    /// (usually <c>DefaultIndex</c> or a specific <c>.Map&lt;T&gt;</c> configuration).
    /// </typeparam>
    /// <remarks>
    /// <para>
    /// This implementation uses a "search-as-you-type" or "fuzzy match" strategy suitable for
    /// general purpose search bars. It does not support complex filtering which should be
    /// handled by specific query repositories.
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// Thread-safe. Designed to be registered as a Singleton or Scoped service.
    /// </threadsafety>
    public class ElasticsearchSearchRepository<T> : ISearchRepository<T> where T : class
    {
        private readonly IElasticClient _elasticClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElasticsearchSearchRepository{T}"/> class.
        /// </summary>
        /// <param name="elasticClient">
        /// The configured NEST client used to communicate with the Elasticsearch cluster.
        /// Must not be null.
        /// </param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="elasticClient"/> is null.</exception>
        public ElasticsearchSearchRepository(IElasticClient elasticClient)
        {
            _elasticClient = elasticClient ?? throw new ArgumentNullException(nameof(elasticClient));
        }

        /// <summary>
        /// Performs a paginated, fuzzy full-text search across all text fields of the document type <typeparamref name="T"/>.
        /// </summary>
        /// <param name="query">
        /// The search term entered by the user. If null or empty, behavior depends on the query construction
        /// (typically matches all or none depending on default operator, but here 'MultiMatch' with empty query might return valid empty or error).
        /// </param>
        /// <param name="page">The 1-based page number. Must be greater than 0.</param>
        /// <param name="pageSize">The number of results per page. Must be greater than 0.</param>
        /// <returns>
        /// A <see cref="PagedResult{T}"/> containing the matching documents and total count metadata.
        /// </returns>
        /// <performance>
        /// <para>
        /// <strong>Network Bound:</strong> The operation is executed remotely on the Elasticsearch cluster.
        /// </para>
        /// <para>
        /// <strong>Cost:</strong> Uses <c>MultiMatch</c> with <c>Fuzziness.Auto</c>, which is computationally more
        /// expensive than exact term matches but provides better user experience for typos.
        /// </para>
        /// </performance>
        public async Task<PagedResult<T>> SearchAsync(string query, int page, int pageSize)
        {
            // VALIDATION:
            // Ensure pagination parameters are within valid ranges to prevent runtime errors or invalid queries.
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            // QUERY EXECUTION:
            // Use the NEST fluent syntax to build the search request.
            var searchResponse = await _elasticClient.SearchAsync<T>(s => s
                .Query(q => q
                    .MultiMatch(m => m
                        // SEARCH STRATEGY:
                        // MultiMatch searches across multiple fields. By default, it searches all text fields.
                        .Query(query)
                        // FUZZINESS:
                        // Auto allows for edit distance based on the length of the term (0 for short, 1 or 2 for longer).
                        // This handles minor typos effectively.
                        .Fuzziness(Fuzziness.Auto)
                    )
                )
                // PAGING:
                // Calculate offset.
                .From((page - 1) * pageSize)
                .Size(pageSize)
            );

            // RESULT MAPPING:
            // Wrap the specific NEST search response into the application's generic PagedResult container.
            // Note: searchResponse.Documents is a shortcut to searchResponse.Hits.Select(h => h.Source).
            return new PagedResult<T>(searchResponse.Documents, (int)searchResponse.Total, page, pageSize);
        }

        /// <summary>
        /// Indexes (creates or updates) a document in the search engine.
        /// </summary>
        /// <param name="document">
        /// The document to be indexed. Must not be null.
        /// If a document with the same ID already exists, it will be overwritten.
        /// </param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="document"/> is null.</exception>
        public async Task IndexAsync(T document)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));

            // UPSERT OPERATION:
            // IndexDocumentAsync creates the document if it doesn't exist, or updates it if it does.
            // The document ID is typically inferred from an 'Id' property on type T by NEST's inference rules.
            await _elasticClient.IndexDocumentAsync(document);
        }

        /// <summary>
        /// Removes a document from the search index by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the document to delete.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <remarks>
        /// If the document does not exist, this operation is generally idempotent and succeeds (depending on client config),
        /// but effectively no change occurs.
        /// </remarks>
        public async Task DeleteAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return;

            // DELETION:
            // Removes the document of type T with the specified ID.
            await _elasticClient.DeleteAsync<T>(id);
        }
    }
}
