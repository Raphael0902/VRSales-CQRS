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
package app_config

import (
	"encoding/json"
	"fmt"
	"os"
	"path/filepath"
	"strings"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
	"github.com/tidwall/sjson"
)

var appConfigSetCmd = &cobra.Command{
	Use:   "set [key] [value]",
	Short: "Sets a specific value in the `appsettings.json` file.",
	Long:  `Sets a specific value in the appsettings.json file using a dot-separated key. For example: 'storia-cli app-config set JwtSettings.Issuer MyNewIssuer'.`,
	Args:  cobra.ExactArgs(2),
	RunE: func(cmd *cobra.Command, args []string) error {
		key := args[0]
		value := args[1]
		outputPath := filepath.Join("src", "API", "appsettings.json")

		// Ensure the config file exists
		content, err := os.ReadFile(outputPath)
		if err != nil {
			if os.IsNotExist(err) {
				pterm.Error.Printf("The configuration file does not exist at %s\n", outputPath)
				pterm.Info.Println("Please run 'storia-cli app-config generate' first.")
				return nil
			}
			return fmt.Errorf("failed to read configuration file: %w", err)
		}

		// Check if the key is valid. We'll check against our AppSettings struct.
		// This is a simplification; a more robust solution might use reflection or a map.
		if !isValidKey(key) {
			pterm.Warning.Printf("The key '%s' is not a standard configuration key. Proceeding anyway.\n", key)
		}

		// Update the JSON
		newContent, err := sjson.Set(string(content), key, value)
		if err != nil {
			return fmt.Errorf("failed to set value for key '%s': %w", key, err)
		}

		// Pretty-print the JSON before writing
		var jsonObj map[string]interface{}
		if err := json.Unmarshal([]byte(newContent), &jsonObj); err != nil {
			return fmt.Errorf("failed to re-format JSON: %w", err)
		}
		prettyJSON, err := json.MarshalIndent(jsonObj, "", "  ")
		if err != nil {
			return fmt.Errorf("failed to re-format JSON for writing: %w", err)
		}

		// Write the updated content back to the file
		if err := os.WriteFile(outputPath, prettyJSON, 0644); err != nil {
			return fmt.Errorf("failed to write updated configuration to %s: %w", outputPath, err)
		}

		pterm.Success.Printf("Successfully set '%s' to '%s' in %s\n", key, value, outputPath)
		return nil
	},
}

// isValidKey checks if the provided key is a known configuration path.
func isValidKey(key string) bool {
	validKeys := []string{
		"ConnectionStrings.DefaultConnection",
		"JwtSettings.Issuer",
		"JwtSettings.Audience",
		"JwtSettings.Secret",
		"Logging.LogLevel.Default",
		"Logging.LogLevel.Microsoft.AspNetCore",
		"AllowedHosts",
	}
	for _, validKey := range validKeys {
		if strings.EqualFold(validKey, key) {
			return true
		}
	}
	return false
}

func init() {
	AppConfigCmd.AddCommand(appConfigSetCmd)
}