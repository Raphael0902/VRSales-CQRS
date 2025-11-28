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

var userDeleteCmd = &cobra.Command{
	Use:   "delete [id]",
	Short: "Deletes a user from the system.",
	Long:  `Deletes a user by their ID. This is a permanent action and will prompt for confirmation. Requires 'user.delete' permission.`,
	Args:  cobra.ExactArgs(1),
	RunE: func(cmd *cobra.Command, args []string) error {
		userID := args[0]

		// --- Confirmation ---
		confirmed, err := pterm.DefaultInteractiveConfirm.
			WithDefaultValue(false).
			Show(fmt.Sprintf("Are you sure you want to delete user %s? This action cannot be undone.", userID))
		if err != nil || !confirmed {
			pterm.Warning.Println("User deletion cancelled.")
			return nil
		}

		// --- Get API URL ---
		apiBaseURL, _ := pterm.DefaultInteractiveTextInput.WithDefaultValue("http://localhost:5000").Show("Enter the API base URL")

		// --- API Call ---
		c, err := client.NewClient(apiBaseURL)
		if err != nil {
			pterm.Error.Println(err)
			return nil
		}

		spinner, _ := pterm.DefaultSpinner.Start(fmt.Sprintf("Attempting to delete user %s...", userID))
		err = c.DeleteUser(userID)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to delete user: %v", err))
			return nil
		}

		spinner.Success(fmt.Sprintf("User %s deleted successfully!", userID))

		return nil
	},
}

func init() {
	UserCmd.AddCommand(userDeleteCmd)
}