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
package db

import (
	"fmt"
	"storia-cli/internal/env"

	"github.com/spf13/cobra"
)

var dbSetProviderCmd = &cobra.Command{
	Use:   "set-provider [provider]",
	Short: "Sets the database provider.",
	Long:  `Sets the database provider. Supported providers are 'sqlserver' and 'postgresql'.`,
	Args:  cobra.ExactArgs(1),
	RunE: func(cmd *cobra.Command, args []string) error {
		provider := args[0]
		if provider != "sqlserver" && provider != "postgresql" {
			return fmt.Errorf("invalid provider. Supported providers are 'sqlserver' and 'postgresql'")
		}

		// Update the .env file
		env.SetConfig("DatabaseProvider", provider)

		// Update docker-compose.yml
		if provider == "sqlserver" {
			env.ToggleService("mssql-db", true)
			env.ToggleService("postgres-db", false)
		} else {
			env.ToggleService("mssql-db", false)
			env.ToggleService("postgres-db", true)
		}

		fmt.Printf("Successfully set database provider to %s\n", provider)
		return nil
	},
}

func init() {
	DbCmd.AddCommand(dbSetProviderCmd)
}