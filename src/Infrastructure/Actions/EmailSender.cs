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
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces.Actions;

namespace StorIA.Infrastructure.Actions
{
    /// <summary>
    /// A simulation of an email delivery service.
    /// In a production environment, this would be replaced by an implementation that connects to
    /// an SMTP server or a cloud provider API (SendGrid, AWS SES).
    /// </summary>
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailSender"/>.
        /// </summary>
        public EmailSender(ILogger<EmailSender> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Simulates sending an email by logging the details.
        /// </summary>
        /// <param name="to">Recipient address.</param>
        /// <param name="subject">Email subject.</param>
        /// <param name="body">Email content.</param>
        public Task SendEmailAsync(string to, string subject, string body)
        {
            _logger.LogInformation("--- MOCK EMAIL ---");
            _logger.LogInformation("To: {To}", to);
            _logger.LogInformation("Subject: {Subject}", subject);
            _logger.LogInformation("Body: {Body}", body);
            _logger.LogInformation("------------------");

            return Task.CompletedTask;
        }
    }
}
