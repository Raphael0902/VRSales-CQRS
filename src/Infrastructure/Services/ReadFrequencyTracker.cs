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

using StackExchange.Redis;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Tracks the read frequency of aggregates using Redis counters.
    /// This data feeds into the <see cref="StorIA.Infrastructure.Background.AdaptiveSnapshotService"/>
    /// to optimize snapshot creation for hot aggregates.
    /// </summary>
    public class ReadFrequencyTracker : IReadFrequencyTracker
    {
        private readonly IConnectionMultiplexer _redis;
        private const string ReadFrequencyKeyPrefix = "reads:aggregate:";

        /// <summary>
        /// Initializes a new instance of the <see cref="ReadFrequencyTracker"/>.
        /// </summary>
        /// <param name="redis">The Redis connection multiplexer.</param>
        public ReadFrequencyTracker(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        /// <summary>
        /// Increments the read counter for a specific aggregate.
        /// </summary>
        /// <param name="aggregateId">The unique identifier of the aggregate.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <remarks>
        /// This is a fire-and-forget style operation but awaited to ensure command dispatch.
        /// It uses the Redis INCR command which is atomic.
        /// </remarks>
        public async Task TrackReadAsync(Guid aggregateId)
        {
            var db = _redis.GetDatabase();
            await db.StringIncrementAsync($"{ReadFrequencyKeyPrefix}{aggregateId}");
        }

        /// <summary>
        /// Retrieves the current read counts for a batch of aggregates.
        /// </summary>
        /// <param name="aggregateIds">The list of aggregate IDs to query.</param>
        /// <returns>A dictionary mapping Aggregate ID to its read count.</returns>
        /// <performance>
        /// Uses Redis pipelining (MGET) to fetch all values in a single network round-trip.
        /// </performance>
        public async Task<Dictionary<Guid, int>> GetReadFrequenciesAsync(IEnumerable<Guid> aggregateIds)
        {
            var db = _redis.GetDatabase();
            var keys = aggregateIds.Select(id => (RedisKey)$"{ReadFrequencyKeyPrefix}{id}").ToArray();

            // Batch retrieval
            var values = await db.StringGetAsync(keys);

            var frequencies = new Dictionary<Guid, int>();
            for (int i = 0; i < aggregateIds.Count(); i++)
            {
                if (values[i].HasValue && int.TryParse(values[i], out int count))
                {
                    frequencies[aggregateIds.ElementAt(i)] = count;
                }
            }
            return frequencies;
        }
    }
}
