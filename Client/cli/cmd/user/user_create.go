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

var userCreateCmd = &cobra.Command{
	Use:   "create",
	Short: "Creates a new user.",
	Long:  `Creates a new user in the system. This is an authenticated action and requires 'user.create' permission.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		// Get values from flags
		apiBaseURL, _ := cmd.Flags().GetString("api-url")
		fullName, _ := cmd.Flags().GetString("full-name")
		email, _ := cmd.Flags().GetString("email")
		password, _ := cmd.Flags().GetString("password")
		role, _ := cmd.Flags().GetString("role")

		// Simple validation
		if fullName == "" || email == "" || password == "" || role == "" {
			return fmt.Errorf("full-name, email, password, and role flags are required")
		}

		pterm.DefaultHeader.Println("Create New User")

		// --- API Call ---
		c, err := client.NewClient(apiBaseURL)
		if err != nil {
			pterm.Error.Println(err)
			return nil
		}

		spinner, _ := pterm.DefaultSpinner.Start("Attempting to create user...")
		user, err := c.CreateUser(&client.RegisterUserRequest{
			FullName: fullName,
			Email:    email,
			Password: password,
			Role:     role,
		})
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to create user: %v", err))
			return nil
		}

		spinner.Success("User created successfully!")
		pterm.DefaultBox.WithTitle("New User Details").Println(
			fmt.Sprintf("ID: %s\nName: %s\nEmail: %s\nRole: %s", user.ID, user.FullName, user.Email, user.Role),
		)

		return nil
	},
}

func init() {
	UserCmd.AddCommand(userCreateCmd)
	userCreateCmd.Flags().String("api-url", "http://localhost:5000", "Base URL of the StorIA-LITE API.")
	userCreateCmd.Flags().String("full-name", "", "Full name of the new user.")
	userCreateCmd.Flags().String("email", "", "Email of the new user.")
	userCreateCmd.Flags().SetAnnotation("email", "validation", []string{"required", "email"})
	userCreateCmd.Flags().String("password", "", "Password for the new user.")
	userCreateCmd.Flags().SetAnnotation("password", "validation", []string{"required"})
	userCreateCmd.Flags().String("role", "Operator", "Role of the new user.")
}