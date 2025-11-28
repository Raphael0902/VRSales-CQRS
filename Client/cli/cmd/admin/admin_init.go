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
	"fmt"
	"storia-cli/internal/client"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

var adminInitCmd = &cobra.Command{
	Use:   "init",
	Short: "Initializes the application by creating the first administrator user.",
	Long:  `Connects to the API to create the initial administrator user. This is typically the first action performed on a new deployment.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.DefaultHeader.Println("Initialize Application: Create Administrator")
		pterm.DefaultBasicText.Println("Please ensure the StorIA-LITE API is running before you continue.")

		// --- Gather User Info ---
		apiBaseURL, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("http://localhost:5000").
			Show("Enter the API base URL")
		if err != nil {
			return fmt.Errorf("failed to get API base URL: %w", err)
		}

		fullName, err := pterm.DefaultInteractiveTextInput.Show("Enter the administrator's full name")
		if err != nil {
			return fmt.Errorf("failed to get full name: %w", err)
		}

		email, err := pterm.DefaultInteractiveTextInput.
			Show("Enter the administrator's email")
		if err != nil {
			return fmt.Errorf("failed to get email: %w", err)
		}

		password, err := pterm.DefaultInteractiveTextInput.
			WithMask("*").
			Show("Enter the administrator's password")
		if err != nil {
			return fmt.Errorf("failed to get password: %w", err)
		}

		// --- API Call ---
		c, err := client.NewClient(apiBaseURL)
		if err != nil {
			pterm.Error.Println(err)
			return nil
		}

		spinner, _ := pterm.DefaultSpinner.Start("Attempting to create admin user...")
		user, err := c.Init(fullName, email, password)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to initialize application: %v", err))
			return nil
		}

		spinner.Success("Administrator created successfully!")
		pterm.DefaultBox.WithTitle("User Details").Println(
			fmt.Sprintf("ID: %s\nName: %s\nEmail: %s\nRole: %s", user.ID, user.FullName, user.Email, user.Role),
		)

		return nil
	},
}

func init() {
	AdminCmd.AddCommand(adminInitCmd)
}