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
	"os"

	"github.com/spf13/cobra"
)

var envInitCmd = &cobra.Command{
	Use:   "init",
	Short: "Initializes a new .env file with default values.",
	Long:  `Initializes a new .env file with default values. This file is used to configure the Storia-LITE environment.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		if _, err := os.Stat(".env"); err == nil {
			return fmt.Errorf("an .env file already exists. Please remove it before initializing a new one")
		}

		file, err := os.Create(".env")
		if err != nil {
			return fmt.Errorf("error creating .env file: %w", err)
		}
		defer file.Close()

		_, err = file.WriteString(
			"MSSQL_SA_PASSWORD=YourStrongPasswordHere\n" +
				"POSTGRES_USER=postgres\n" +
				"POSTGRES_PASSWORD=changeme\n" +
				"POSTGRES_DB=storia\n",
		)
		if err != nil {
			return fmt.Errorf("error writing to .env file: %w", err)
		}

		fmt.Println("Successfully created .env file.")
		return nil
	},
}

func init() {
	EnvCmd.AddCommand(envInitCmd)
}