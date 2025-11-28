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

var userUpdateCmd = &cobra.Command{
	Use:   "update [id]",
	Short: "Updates a user's details.",
	Long:  `Updates a user's details by their ID. At least one flag must be provided to specify what to update. Requires 'user.update' permission.`,
	Args:  cobra.ExactArgs(1),
	RunE: func(cmd *cobra.Command, args []string) error {
		userID := args[0]

		// --- Check if at least one flag is set ---
		if !cmd.Flags().Changed("full-name") && !cmd.Flags().Changed("email") && !cmd.Flags().Changed("role") && !cmd.Flags().Changed("active") {
			pterm.Error.Println("You must provide at least one flag to update (e.g., --full-name, --email).")
			return nil
		}

		// --- Build Request Payload ---
		requestPayload := &client.UpdateUserRequest{}
		if cmd.Flags().Changed("full-name") {
			val, _ := cmd.Flags().GetString("full-name")
			requestPayload.FullName = &val
		}
		if cmd.Flags().Changed("email") {
			val, _ := cmd.Flags().GetString("email")
			requestPayload.Email = &val
		}
		if cmd.Flags().Changed("role") {
			val, _ := cmd.Flags().GetString("role")
			requestPayload.Role = &val
		}
		if cmd.Flags().Changed("active") {
			val, _ := cmd.Flags().GetBool("active")
			requestPayload.IsActive = &val
		}

		// --- Get API URL ---
		apiBaseURL, _ := pterm.DefaultInteractiveTextInput.WithDefaultValue("http://localhost:5000").Show("Enter the API base URL")

		// --- API Call ---
		c, err := client.NewClient(apiBaseURL)
		if err != nil {
			pterm.Error.Println(err)
			return nil
		}

		spinner, _ := pterm.DefaultSpinner.Start(fmt.Sprintf("Attempting to update user %s...", userID))
		user, err := c.UpdateUser(userID, requestPayload)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to update user: %v", err))
			return nil
		}

		spinner.Success(fmt.Sprintf("User %s updated successfully!", userID))
		pterm.DefaultBox.WithTitle("Updated User Details").Println(
			fmt.Sprintf("ID: %s\nName: %s\nEmail: %s\nRole: %s\nActive: %t", user.ID, user.FullName, user.Email, user.Role, user.IsActive),
		)

		return nil
	},
}

func init() {
	UserCmd.AddCommand(userUpdateCmd)
	userUpdateCmd.Flags().String("full-name", "", "The user's new full name.")
	userUpdateCmd.Flags().String("email", "", "The user's new email address.")
	userUpdateCmd.Flags().String("role", "", "The user's new role.")
	userUpdateCmd.Flags().Bool("active", false, "Set the user's active status (true or false).")
}