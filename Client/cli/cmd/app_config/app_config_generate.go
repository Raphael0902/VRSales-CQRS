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

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

// AppSettings defines the structure for the appsettings.json file.
type AppSettings struct {
	ConnectionStrings struct {
		DefaultConnection string `json:"DefaultConnection"`
	} `json:"ConnectionStrings"`
	JwtSettings struct {
		Issuer   string `json:"Issuer"`
		Audience string `json:"Audience"`
		Secret   string `json:"Secret"`
	} `json:"JwtSettings"`
	Logging struct {
		LogLevel struct {
			Default           string `json:"Default"`
			MicrosoftAspNetCore string `json:"Microsoft.AspNetCore"`
		} `json:"LogLevel"`
	} `json:"Logging"`
	AllowedHosts string `json:"AllowedHosts"`
}

var appConfigGenerateCmd = &cobra.Command{
	Use:   "generate",
	Short: "Generates a new `appsettings.json` file interactively.",
	Long:  `Guides the user through a series of prompts to generate the appsettings.json file needed by the StorIA-LITE API. This will overwrite any existing file.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.DefaultHeader.Println("StorIA-LITE API Configuration Generator")
		pterm.DefaultBasicText.Println("This wizard will generate a new `appsettings.json` file.")

		// --- Database Connection ---
		dbConnectionString, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("Host=localhost;Port=5432;Database=storia;Username=postgres;Password=your_password").
			Show("Enter the PostgreSQL connection string")
		if err != nil {
			return fmt.Errorf("failed to get database connection string: %w", err)
		}

		// --- JWT Configuration ---
		pterm.DefaultSection.Println("JWT Configuration")
		jwtIssuer, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("StorIA-LITE").
			Show("Enter the JWT Issuer")
		if err != nil {
			return fmt.Errorf("failed to get JWT issuer: %w", err)
		}

		jwtAudience, err := pterm.DefaultInteractiveTextInput.
			WithDefaultValue("StorIA-LITE-Users").
			Show("Enter the JWT Audience")
		if err != nil {
			return fmt.Errorf("failed to get JWT audience: %w", err)
		}

		jwtSecret, err := pterm.DefaultInteractiveTextInput.
			WithMask("*").
			Show("Enter the JWT Secret Key (will be hidden)")
		if err != nil {
			return fmt.Errorf("failed to get JWT secret: %w", err)
		}

		// --- JSON Structure ---
		settings := AppSettings{
			AllowedHosts: "*",
		}
		settings.ConnectionStrings.DefaultConnection = dbConnectionString
		settings.JwtSettings.Issuer = jwtIssuer
		settings.JwtSettings.Audience = jwtAudience
		settings.JwtSettings.Secret = jwtSecret
		settings.Logging.LogLevel.Default = "Information"
		settings.Logging.LogLevel.MicrosoftAspNetCore = "Warning"

		// --- File Path & Write ---
		outputPath := filepath.Join("src", "API", "appsettings.json")

		outputDir := filepath.Dir(outputPath)
		if err := os.MkdirAll(outputDir, os.ModePerm); err != nil {
			return fmt.Errorf("failed to create directory at %s: %w", outputDir, err)
		}

		settingsJSON, err := json.MarshalIndent(settings, "", "  ")
		if err != nil {
			return fmt.Errorf("failed to serialize settings to JSON: %w", err)
		}

		if err := os.WriteFile(outputPath, settingsJSON, 0644); err != nil {
			return fmt.Errorf("failed to write appsettings.json to %s: %w", outputPath, err)
		}

		pterm.Success.Printf("Configuration successful!\nThe `appsettings.json` file has been created at: %s\n", outputPath)
		return nil
	},
}

func init() {
	AppConfigCmd.AddCommand(appConfigGenerateCmd)
}