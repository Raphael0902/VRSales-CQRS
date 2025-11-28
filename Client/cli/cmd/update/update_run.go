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
package update

import (
	"fmt"
	"os"

	"github.com/blang/semver"
	"github.com/pterm/pterm"
	"github.com/rhysd/go-github-selfupdate/selfupdate"
	"github.com/spf13/cobra"
)

func init() {
	UpdateCmd.AddCommand(updateRunCmd)
}

var updateRunCmd = &cobra.Command{
	Use:   "run",
	Short: "Update the CLI to the latest version",
	Long:  `Checks for the latest stable release on GitHub and updates the CLI executable.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.Info.Println("Checking for updates...")
		latest, found, err := selfupdate.DetectLatest("phkaiser13/Storia-LITE")
		if err != nil {
			return fmt.Errorf("error detecting latest version: %w", err)
		}

		currentVersion, err := semver.Parse(cmd.Version)
		if err != nil {
			return fmt.Errorf("could not parse current version: %w", err)
		}

		if !found || latest.Version.LTE(currentVersion) {
			pterm.Success.Printf("Current version %s is the latest.\n", cmd.Version)
			return nil
		}

		pterm.Warning.Printf("New version available: %s", latest.Version)
		confirm, _ := pterm.DefaultInteractiveConfirm.WithDefaultText(fmt.Sprintf("Do you want to update to version %s?", latest.Version)).Show()

		if !confirm {
			pterm.Info.Println("Update cancelled.")
			return nil
		}

		pterm.Info.Println("Updating...")
		exe, err := os.Executable()
		if err != nil {
			return fmt.Errorf("could not locate executable path: %w", err)
		}

		if err := selfupdate.UpdateTo(latest.AssetURL, exe); err != nil {
			return fmt.Errorf("error updating binary: %w", err)
		}

		pterm.Success.Printf("Successfully updated to version %s!\n", latest.Version)
		return nil
	},
}