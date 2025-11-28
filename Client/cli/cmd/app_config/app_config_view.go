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
	"fmt"
	"os"
	"path/filepath"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
	"github.com/tidwall/gjson"
)

var appConfigViewCmd = &cobra.Command{
	Use:   "view [key]",
	Short: "Displays the `appsettings.json` file or a specific key.",
	Long:  `Displays the entire appsettings.json file. If a specific key (using dot notation) is provided, it will display only that value.`,
	Args:  cobra.MaximumNArgs(1),
	RunE: func(cmd *cobra.Command, args []string) error {
		outputPath := filepath.Join("src", "API", "appsettings.json")

		content, err := os.ReadFile(outputPath)
		if err != nil {
			if os.IsNotExist(err) {
				pterm.Error.Printf("The configuration file does not exist at %s\n", outputPath)
				pterm.Info.Println("Please run 'storia-cli app-config generate' first.")
				return nil
			}
			return fmt.Errorf("failed to read configuration file: %w", err)
		}

		if len(args) == 1 {
			// A specific key is requested
			key := args[0]
			value := gjson.Get(string(content), key)
			if !value.Exists() {
				pterm.Warning.Printf("The key '%s' does not exist in the configuration file.\n", key)
				return nil
			}
			pterm.DefaultBox.WithTitle(key).Println(value.String())
		} else {
			// Display the whole file
			pterm.DefaultBox.WithTitle(outputPath).Println(string(content))
		}

		return nil
	},
}

func init() {
	AppConfigCmd.AddCommand(appConfigViewCmd)
}