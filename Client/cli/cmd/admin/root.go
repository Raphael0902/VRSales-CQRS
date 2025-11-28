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
package admin

import (
	"github.com/spf13/cobra"
)

// AdminCmd is the root command for all admin-related tasks.
var AdminCmd = &cobra.Command{
	Use:   "admin",
	Short: "Handles administrative tasks for the API.",
	Long:  `A parent command for all administrative actions, such as initializing the instance.`,
}

func init() {
	// Here, we will add any subcommands that are part of the 'admin' group.
	// For example: AdminCmd.AddCommand(someSubCommand)
}