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
package app_config

import (
	"github.com/spf13/cobra"
)

// AppConfigCmd represents the base command for application configuration management.
var AppConfigCmd = &cobra.Command{
	Use:   "app-config",
	Short: "Manages the API's appsettings.json file.",
	Long:  `Provides a suite of commands to manage the appsettings.json for the StorIA-LITE API, including generating, viewing, and setting specific values.`,
}

func init() {
	// Subcommands will be added here.
}