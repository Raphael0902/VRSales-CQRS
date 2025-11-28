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
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces.Actions;
using StorIA.Core.Domain.Events;

namespace StorIA.Infrastructure.Actions
{
    /// <summary>
    /// Executes the "SendEmail" workflow action by parsing the configuration and invoking the email sender.
    /// </summary>
    public class SendEmailActionHandler : IWorkflowActionHandler
    {
        // Configuration DTO for deserialization.
        private class SendEmailActionConfig
        {
            public string To { get; set; } = string.Empty;
            public string Subject { get; set; } = string.Empty;
            public string Body { get; set; } = string.Empty;
        }

        /// <inheritdoc />
        public string ActionType => "SendEmail";

        private readonly IEmailSender _emailSender;
        private readonly ILogger<SendEmailActionHandler> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SendEmailActionHandler"/>.
        /// </summary>
        public SendEmailActionHandler(IEmailSender emailSender, ILogger<SendEmailActionHandler> logger)
        {
            _emailSender = emailSender;
            _logger = logger;
        }

        /// <inheritdoc />
        /// <remarks>
        /// <para>
        /// <b>Behavior:</b>
        /// Deserializes the JSON configuration to extract recipient, subject, and body.
        /// Performs validation on these fields before sending.
        /// </para>
        /// </remarks>
        public async Task ExecuteAsync(string configurationJson, IDomainEvent triggeringEvent)
        {
            if (string.IsNullOrWhiteSpace(configurationJson))
            {
                _logger.LogWarning("SendEmail action configuration is empty. Skipping.");
                return;
            }

            SendEmailActionConfig config;
            try
            {
                config = JsonSerializer.Deserialize<SendEmailActionConfig>(configurationJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                         ?? throw new JsonException("Deserialized configuration is null.");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize SendEmail action configuration: {ConfigurationJson}", configurationJson);
                return;
            }

            if (config == null || string.IsNullOrWhiteSpace(config.To) || string.IsNullOrWhiteSpace(config.Subject))
            {
                _logger.LogError("SendEmail action configuration is invalid or missing required fields (To, Subject). Configuration: {ConfigurationJson}", configurationJson);
                return;
            }

            _logger.LogInformation("Executing SendEmail action for event {EventName}. Sending email to {Recipient} with subject '{Subject}'",
                triggeringEvent.GetType().Name, config.To, config.Subject);

            await _emailSender.SendEmailAsync(config.To, config.Subject, config.Body);
        }
    }
}
