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
using System.Linq;
using System.Threading.Tasks;

using Nest;

using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Features.Audit.Queries;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Search.Elasticsearch
{
    /// <summary>
    /// Provides an Elasticsearch-backed implementation for querying audit trail logs.
    /// Acts as the read-model adapter for the Audit Trail subsystem.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This repository executes read-only queries against the <c>storia-audit-log-*</c> index pattern.
    /// It translates the application's agnostic <see cref="GetAuditLogsQuery"/> into a
    /// specific Elasticsearch Boolean Query (DSL).
    /// </para>
    /// <para>
    /// <strong>Invariants:</strong>
    /// <list type="bullet">
    /// <item>Does not perform write operations (indices are append-only via the ingestion pipeline).</item>
    /// <item>Always returns a valid collection (empty if no matches), never null.</item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// This class is stateless and thread-safe. The underlying <see cref="IElasticClient"/> is
    /// also thread-safe and designed to be shared across the application.
    /// </threadsafety>
    public class ElasticsearchAuditQueryRepository : IAuditQueryRepository
    {
        private readonly IElasticClient _elasticClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElasticsearchAuditQueryRepository"/> class.
        /// </summary>
        /// <param name="elasticClient">
        /// The configured NEST client. Must not be null.
        /// Should be configured with the appropriate connection settings for the cluster.
        /// </param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="elasticClient"/> is null.</exception>
        public ElasticsearchAuditQueryRepository(IElasticClient elasticClient)
        {
            _elasticClient = elasticClient ?? throw new ArgumentNullException(nameof(elasticClient));
        }

        /// <summary>
        /// Retrieves a paginated list of audit logs matching the specified filter criteria.
        /// </summary>
        /// <param name="query">
        /// The query object containing filters (UserId, EventType, DateRange) and pagination parameters.
        /// </param>
        /// <returns>
        /// A task representing the asynchronous operation. The task result contains an
        /// <see cref="IEnumerable{AuditLogDto}"/> of the matching audit records.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="query"/> is null.</exception>
        /// <exception cref="Exception">
        /// Propagates any network or transport-level exceptions thrown by the Elasticsearch client.
        /// </exception>
        /// <performance>
        /// <para>
        /// <strong>IO Bound:</strong> Delegates execution to the Elasticsearch cluster.
        /// </para>
        /// <para>
        /// <strong>Latency:</strong> Dependent on the complexity of the filter and the cluster's load.
        /// Uses structured queries (Term/Range) which are generally cached by Elasticsearch.
        /// </para>
        /// </performance>
        public async Task<IEnumerable<AuditLogDto>> GetLogsAsync(GetAuditLogsQuery query)
        {
            // GUARD CLAUSE: Ensure the query object is valid before proceeding.
            if (query == null) throw new ArgumentNullException(nameof(query));

            // QUERY CONSTRUCTION:
            // We build the query using the NEST Fluent API.
            // Using a BoolQuery allows us to combine multiple filter conditions (must match).
            // We target the wildcard index "storia-audit-log-*" to search across all time-partitioned indices.
            var searchResponse = await _elasticClient.SearchAsync<EnrichedAuditEvent>(s => s
                .Index("storia-audit-log-*")
                // PAGINATION:
                // Elasticsearch uses explicit From/Size for pagination.
                // Caution: Deep pagination (large 'From' values) can be inefficient in distributed systems.
                .From((query.Page - 1) * query.PageSize)
                .Size(query.PageSize)
                // SORTING:
                // Sort by 'OccurredOn'. Defaults to Ascending (Oldest first) unless 'timestamp_desc' is explicitly requested.
                .Sort(ss => ss.Field(f => f.OccurredOn, query.SortOrder == "timestamp_desc" ? SortOrder.Descending : SortOrder.Ascending))
                .Query(q =>
                {
                    var boolQuery = new BoolQuery();
                    var filters = new List<QueryContainer>();

                    // FILTER: UserId (Exact Match)
                    // We use TermQuery for exact matching on the GUID.
                    if (!string.IsNullOrWhiteSpace(query.UserId) && Guid.TryParse(query.UserId, out var userId))
                    {
                        // TYPE SAFETY: usage of Infer.Field ensures we refactor-safe the property name.
                        filters.Add(new TermQuery { Field = Infer.Field<EnrichedAuditEvent>(f => f.UserId), Value = userId });
                    }

                    // FILTER: EventType (Full Text / Match)
                    // We use MatchQuery here, which analyzes the input.
                    // Ideally, for exact enum-like matching, a Keyword field and TermQuery would be preferred,
                    // but MatchQuery is more flexible if the mapping is standard text.
                    if (!string.IsNullOrWhiteSpace(query.EventType))
                    {
                        filters.Add(new MatchQuery { Field = Infer.Field<EnrichedAuditEvent>(f => f.EventType), Query = query.EventType });
                    }

                    // FILTER: Date Range
                    // Filters by the 'OccurredOn' timestamp.
                    if (query.StartDate.HasValue || query.EndDate.HasValue)
                    {
                        filters.Add(new DateRangeQuery
                        {
                            Field = Infer.Field<EnrichedAuditEvent>(f => f.OccurredOn),
                            GreaterThanOrEqualTo = query.StartDate,
                            LessThanOrEqualTo = query.EndDate
                        });
                    }

                    boolQuery.Must = filters;
                    return boolQuery;
                }));

            // MAPPING:
            // Transform the raw Elasticsearch hits (EnrichedAuditEvent) into the application DTOs (AuditLogDto).
            // This decouples the search provider's internal model from the application's presentation model.
            var auditLogs = new List<AuditLogDto>();

            // HOT PATH:
            // Iterating over hits. The 'Source' property contains the deserialized document.
            // We map only the fields necessary for the list view to minimize memory footprint.
            foreach (var hit in searchResponse.Hits)
            {
                auditLogs.Add(new AuditLogDto
                {
                    Id = hit.Id, // Elasticsearch document ID
                    Timestamp = hit.Source.OccurredOn,
                    EventName = hit.Source.EventType,
                    UserId = hit.Source.UserId,
                    IpAddress = hit.Source.IpAddress,
                    UserAgent = hit.Source.UserAgent,
                    Details = hit.Source.EventBody
                });
            }

            return auditLogs;
        }
    }
}
