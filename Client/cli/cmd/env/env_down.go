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
package env

import (
	"fmt"
	"os/exec"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

func init() {
	EnvCmd.AddCommand(envDownCmd)
}

var envDownCmd = &cobra.Command{
	Use:   "down",
	Short: "Stops the local development environment",
	Long:  `Stops and removes all the containers related to the local development environment using Docker Compose.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.Info.Println("Stopping the local development environment...")

		dockerComposeCmd := exec.Command("docker-compose", "-f", "docker/docker-compose.yml", "-f", "docker-compose.override.yml", "down")

		output, err := dockerComposeCmd.CombinedOutput()
		if err != nil {
			pterm.Error.Printf("Failed to stop the environment: %v\n", err)
			fmt.Println(string(output))
			return err
		}

		pterm.Success.Println("Local development environment stopped successfully.")
		fmt.Println(string(output))
		return nil
	},
}