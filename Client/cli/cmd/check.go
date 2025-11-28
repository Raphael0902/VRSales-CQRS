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
package cmd

import (
	"fmt"
	"net/http"
	"time"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

var checkCmd = &cobra.Command{
	Use:   "check",
	Short: "Checks the health and connectivity of the StorIA-LITE API.",
	Long:  `Pings the API's base URL to ensure it is running and accessible.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.DefaultHeader.Println("StorIA-LITE API Health Check")

		apiBaseURL, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("http://localhost:5000").
			Show("Enter the API base URL to check")
		if err != nil {
			return fmt.Errorf("failed to get API base URL: %w", err)
		}

		spinner, _ := pterm.DefaultSpinner.Start(fmt.Sprintf("Pinging %s...", apiBaseURL))
		client := &http.Client{
			Timeout: 10 * time.Second,
		}

		resp, err := client.Get(apiBaseURL)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to connect to the API: %v", err))
			return nil // Return nil to prevent cobra from printing the error twice
		}
		defer resp.Body.Close()

		if resp.StatusCode >= 200 && resp.StatusCode < 300 {
			spinner.Success(fmt.Sprintf("Success! The API at %s is responding. Status: %s", apiBaseURL, resp.Status))
		} else {
			spinner.Warning(fmt.Sprintf("Failure. The API at %s returned a non-success status: %s", apiBaseURL, resp.Status))
		}

		return nil
	},
}

func init() {
	rootCmd.AddCommand(checkCmd)
}