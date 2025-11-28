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
	"encoding/json"
	"fmt"
	"io"
	"net/http"
	"os"
	"strings"
	"time"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
	"github.com/tidwall/gjson"
)

// Version is set at build time
var Version = "v0.1.0-dev"

var versionCmd = &cobra.Command{
	Use:   "version",
	Short: "Prints the version numbers of the CLI and the API.",
	Long:  `Displays the version of the CLI and attempts to connect to the API to retrieve its version as well.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.Printf("Storia-CLI Version: %s\n", Version)

		// --- Get API URL ---
		apiBaseURL, _ := cmd.Flags().GetString("api-url")
		if apiBaseURL == "" {
			// If flag is not set, try to read from config file as a fallback
			configPath := "src/API/appsettings.json"
			// This is a best-effort read, so we ignore the error if the file doesn't exist.
			if content, err := os.ReadFile(configPath); err == nil {
				// We assume the API URL might be stored under a key like "AppUrl" or similar.
				// This is a hypothetical key. A better approach would be a dedicated config file for the CLI.
				value := gjson.Get(string(content), "Logging.LogLevel.Default") // Placeholder key
				if value.Exists() {
					// This part is just an example. In a real scenario, you'd have a known key
					// for the API URL. For now, we'll just fall through to the interactive prompt.
				}
			}

			// If still empty after checking config, prompt the user.
			// This will be the most common path.
			var err error
			apiBaseURL, err = pterm.DefaultInteractiveTextInput.
				WithDefaultValue("http://localhost:5000").
				Show("Enter the API base URL to check its version")
			if err != nil {
				pterm.Warning.Println("Could not determine API version without a URL.")
				return nil
			}
		}

		// --- API Call ---
		url := fmt.Sprintf("%s/api/system/version", strings.TrimSuffix(apiBaseURL, "/"))
		spinner, _ := pterm.DefaultSpinner.Start(fmt.Sprintf("Checking API version at %s...", url))

		client := &http.Client{Timeout: 5 * time.Second}
		resp, err := client.Get(url)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Could not connect to API: %v", err))
			return nil
		}
		defer resp.Body.Close()

		if resp.StatusCode == http.StatusOK {
			body, err := io.ReadAll(resp.Body)
			if err != nil {
				spinner.Fail(fmt.Sprintf("Failed to read API response: %v", err))
				return nil
			}

			var apiVersion ApiVersionResponse
			if err := json.Unmarshal(body, &apiVersion); err != nil {
				spinner.Fail(fmt.Sprintf("Failed to parse API version response: %v", err))
				pterm.DefaultBasicText.Println("Raw response:", string(body))
				return nil
			}
			spinner.Success(fmt.Sprintf("Successfully connected to API."))
			pterm.Printf("Storia-API Version: %s\n", apiVersion.Version)
		} else {
			spinner.Fail(fmt.Sprintf("API returned a non-success status: %s", resp.Status))
		}

		return nil
	},
}

func init() {
	rootCmd.AddCommand(versionCmd)
	// Add a flag to optionally provide the URL non-interactively
	versionCmd.Flags().String("api-url", "", "The base URL of the StorIA-LITE API")
}