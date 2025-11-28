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
	"storia-cli/internal/env"

	"github.com/spf13/cobra"
)

var envConfigCmd = &cobra.Command{
	Use:   "config [key] [value]",
	Short: "Sets a key-value pair in the .env file.",
	Long:  `Sets a key-value pair in the .env file. This is useful for setting environment variables for your local development environment.`,
	Args:  cobra.ExactArgs(2),
	RunE: func(cmd *cobra.Command, args []string) error {
		key := args[0]
		value := args[1]
		env.SetConfig(key, value)
		fmt.Printf("Successfully set %s to %s in .env file.\n", key, value)
		return nil
	},
}

func init() {
	EnvCmd.AddCommand(envConfigCmd)
}