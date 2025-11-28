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
package connector

import (
	"fmt"
	"storia-cli/internal/client"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

var connectorListCmd = &cobra.Command{
	Use:   "list",
	Short: "Lists all available connectors.",
	Long:  `Lists all available connectors in the system.`,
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

		spinner, _ := pterm.DefaultSpinner.Start("Fetching connectors...")
		connectors, err := c.ListConnectors()
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to fetch connectors: %v", err))
			return nil
		}
		spinner.Success("Successfully fetched connectors.")

		// Display connectors in a table
		tableData := pterm.TableData{{"Name", "Version", "Description", "Active"}}
		for _, connector := range connectors {
			tableData = append(tableData, []string{connector.Name, connector.Version, connector.Description, fmt.Sprintf("%t", connector.IsActive)})
		}
		pterm.DefaultTable.WithHasHeader().WithData(tableData).Render()

		return nil
	},
}

func init() {
	ConnectorCmd.AddCommand(connectorListCmd)
}