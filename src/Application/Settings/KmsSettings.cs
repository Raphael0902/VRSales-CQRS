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

namespace StorIA.Core.Application.Settings;

/// <summary>
/// Configuration settings for the Key Management Service.
/// </summary>
public class KmsSettings
{
    /// <summary>
    /// The provider to use for key management (e.g., "InMemory", "Cloud").
    /// </summary>
    public string Provider { get; set; } = "InMemory";

    /// <summary>
    /// Mappings from data classification tags to specific master key identifiers.
    /// </summary>
    public Dictionary<string, string>? DataClassificationKeyMappings { get; set; }
}
