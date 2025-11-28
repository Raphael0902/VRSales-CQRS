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
package auth

import (
	"fmt"
	"storia-cli/internal/auth"
	"storia-cli/internal/client"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

var loginCmd = &cobra.Command{
	Use:   "login",
	Short: "Authenticates with the API and saves the session token.",
	Long:  `Prompts for user credentials, authenticates against the API's /api/auth/login endpoint, and saves the received JWT to a local configuration file for subsequent commands.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.DefaultHeader.Println("API Authentication")

		// --- Get API URL and Credentials ---
		apiBaseURL, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("http://localhost:5000").
			Show("Enter the API base URL")
		if err != nil {
			return fmt.Errorf("failed to get API base URL: %w", err)
		}

		email, err := pterm.DefaultInteractiveTextInput.Show("Enter your email")
		if err != nil {
			return fmt.Errorf("failed to get email: %w", err)
		}

		password, err := pterm.DefaultInteractiveTextInput.
			WithMask("*").
			Show("Enter your password")
		if err != nil {
			return fmt.Errorf("failed to get password: %w", err)
		}

		// --- API Call ---
		c, err := client.NewClient(apiBaseURL)
		if err != nil {
			pterm.Error.Println(err)
			return nil
		}

		spinner, _ := pterm.DefaultSpinner.Start("Attempting to log in...")
		authResult, err := c.Login(email, password)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Authentication failed: %v", err))
			return nil
		}

		tokenCache := &auth.TokenCache{
			AccessToken:  authResult.AccessToken,
			RefreshToken: authResult.RefreshToken,
		}

		if err := auth.SaveTokens(tokenCache); err != nil {
			spinner.Fail("Login successful, but failed to save session token.")
			return err
		}

		spinner.Success("Login successful! Session token saved.")

		return nil
	},
}

func init() {
	AuthCmd.AddCommand(loginCmd)
}