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

var connectorGetCmd = &cobra.Command{
	Use:   "get [name]",
	Short: "Gets a specific connector by name.",
	Long:  `Gets a specific connector by name.`,
	Args:  cobra.ExactArgs(1),
	RunE: func(cmd *cobra.Command, args []string) error {
		connectorName := args[0]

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

		spinner, _ := pterm.DefaultSpinner.Start(fmt.Sprintf("Fetching connector %s...", connectorName))
		connector, err := c.GetConnector(connectorName)
		if err != nil {
			spinner.Fail(fmt.Sprintf("Failed to fetch connector: %v", err))
			return nil
		}
		spinner.Success("Successfully fetched connector.")

		pterm.DefaultBox.WithTitle("Connector Details").Println(
			fmt.Sprintf("Name: %s\nVersion: %s\nDescription: %s\nActive: %t", connector.Name, connector.Version, connector.Description, connector.IsActive),
		)

		return nil
	},
}

func init() {
	ConnectorCmd.AddCommand(connectorGetCmd)
}