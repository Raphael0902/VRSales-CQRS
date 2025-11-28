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
	"os"
	"storia-cli/cmd/admin"
	"storia-cli/cmd/app_config"
	"storia-cli/cmd/auth"
	"storia-cli/cmd/connector"
	"storia-cli/cmd/db"
	"storia-cli/cmd/deploy"
	"storia-cli/cmd/env"
	"storia-cli/cmd/events"
	"storia-cli/cmd/tenant"
	updateCmd "storia-cli/cmd/update"
	"storia-cli/cmd/user"
	"storia-cli/internal/update"

	"github.com/spf13/cobra"
)

var rootCmd = &cobra.Command{
	Use:   "storia-cli",
	Short: "A CLI tool for managing and configuring a StorIA-LITE instance.",
	Long:  `A CLI tool for managing and configuring a StorIA-LITE instance.`,
}

func init() {
	rootCmd.AddCommand(admin.AdminCmd)
	rootCmd.AddCommand(app_config.AppConfigCmd)
	rootCmd.AddCommand(auth.AuthCmd)
	rootCmd.AddCommand(connector.ConnectorCmd)
	rootCmd.AddCommand(db.DbCmd)
	rootCmd.AddCommand(deploy.DeployCmd)
	rootCmd.AddCommand(env.EnvCmd)
	rootCmd.AddCommand(events.EventsCmd)
	rootCmd.AddCommand(tenant.TenantCmd)
	rootCmd.AddCommand(updateCmd.UpdateCmd)
	rootCmd.AddCommand(user.UserCmd)
}

// Execute adds all child commands to the root command and sets flags appropriately.
// This is called by main.main(). It only needs to happen once to the rootCmd.
func Execute(version string) {
	rootCmd.Version = version

	// Before any command runs, check for updates.
	// The check runs in the background and only once.
	update.CheckForUpdates(rootCmd.Version)

	if err := rootCmd.Execute(); err != nil {
		fmt.Println(err)
		os.Exit(1)
	}
}

// GetRootCmd returns the root cobra command.
// This is used by the TUI to get the list of commands.
func GetRootCmd() *cobra.Command {
	return rootCmd
}