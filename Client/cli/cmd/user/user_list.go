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
package user

import (
	"fmt"
	"storia-cli/internal/client"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

var userListCmd = &cobra.Command{
	Use:   "list",
	Short: "Lists all users in the system.",
	Long:  `Retrieves and displays a list of all users from the API. Requires authentication.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		apiBaseURL, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("http://localhost:5000").
			Show("Enter the API base URL")
		if err != nil {
			return fmt.Errorf("failed to get API base URL: %w", err)
		}

		c, err := client.NewClient(apiBaseURL)
		if err != nil {
			pterm.Error.Println(err)
			return nil
		}

		spinner, _ := pterm.DefaultSpinner.Start("Fetching users...")
		users, err := c.ListUsers()
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to fetch users: %v", err))
			return nil
		}
		spinner.Success("Successfully fetched users.")

		// Display users in a table
		tableData := pterm.TableData{{"ID", "Full Name", "Email", "Role", "Active"}}
		for _, user := range users.Items {
			tableData = append(tableData, []string{user.ID, user.FullName, user.Email, user.Role, fmt.Sprintf("%t", user.IsActive)})
		}
		pterm.DefaultTable.WithHasHeader().WithData(tableData).Render()

		return nil
	},
}

func init() {
	UserCmd.AddCommand(userListCmd)
}