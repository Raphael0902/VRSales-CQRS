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
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Api.Controllers
{
    /// <summary>
    /// Provides administrative endpoints for system governance, debugging, and low-level operations.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Access to this controller is strictly restricted to users with the "Admin" role.
    /// It exposes sensitive functionality like inspecting raw event streams and triggering system-wide maintenance tasks.
    /// </para>
    /// </remarks>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/admin")]
    [Authorize(Roles = "Admin")] // SECURITY: Role-based access control.
    public class AdminController : ControllerBase
    {
        private readonly IEventStore _eventStore;
        private readonly IMessageBroker _messageBroker;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminController"/> class.
        /// </summary>
        /// <param name="eventStore">The raw event store interface.</param>
        /// <param name="messageBroker">The message broker for publishing system commands.</param>
        public AdminController(IEventStore eventStore, IMessageBroker messageBroker)
        {
            _eventStore = eventStore;
            _messageBroker = messageBroker;
        }

        /// <summary>
        /// Retrieves the full, immutable history of domain events for a specific aggregate.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This endpoint is critical for debugging and auditing. It returns the sequence of events that
        /// constitute the current state of an aggregate.
        /// </para>
        /// </remarks>
        /// <param name="id">The unique identifier of the aggregate to inspect.</param>
        /// <returns>A structured list of all domain events associated with the aggregate ID.</returns>
        /// <response code="200">Returns the event history.</response>
        /// <response code="404">If no events are found for the given ID.</response>
        [HttpGet("aggregates/{id}/history")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAggregateHistory(Guid id)
        {
            // QUERY: Fetch raw events from the event store.
            var events = await _eventStore.GetEventsForAggregateAsync(id);

            if (!events.Any())
            {
                return NotFound($"No history found for aggregate with ID {id}.");
            }

            // PROJECTION:
            // Transform the events into a readable response format.
            // We expose the event type name to help identify the nature of the change.
            var historyResponse = new
            {
                AggregateId = id,
                EventCount = events.Count,
                History = events.Select(e => new
                {
                    EventType = e.GetType().Name,
                    EventData = e
                })
            };

            return Ok(historyResponse);
        }

        /// <summary>
        /// Triggers a full, asynchronous rebuild of all read model projections from the event store.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Warning:</b> This is a resource-intensive operation that replays the entire event history.
        /// It should only be performed during maintenance windows or when correcting data inconsistencies.
        /// </para>
        /// <para>
        /// The operation is offloaded to a background worker via the message broker.
        /// </para>
        /// </remarks>
        /// <returns>An Accepted (202) response indicating the command has been queued.</returns>
        [HttpPost("projections/rebuild")]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        public async Task<IActionResult> RebuildProjections()
        {
            // COMMAND:
            // Publish a system command to trigger the rebuild process.
            // Routing Key: "projections.rebuild" targets the specific consumer responsible for this task.
            await _messageBroker.PublishAsync(new { Command = "RebuildProjections" }, "system.commands", "projections.rebuild");

            return Accepted(new { Message = "Projection rebuild process has been initiated." });
        }
    }
}
