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
	"storia-cli/internal/env"

	"github.com/spf13/cobra"
	"gopkg.in/yaml.v3"
)

var (
	enableService  string
	disableService string
)

var envServicesCmd = &cobra.Command{
	Use:   "services",
	Short: "Manage services in docker-compose.yml.",
	Long:  `List, enable, or disable services in the docker/docker-compose.yml file.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		if enableService != "" {
			return env.ToggleService(enableService, true)
		}
		if disableService != "" {
			return env.ToggleService(disableService, false)
		}
		return listServices()
	},
}

func listServices() error {
	services, err := getServices()
	if err != nil {
		return err
	}

	fmt.Println("Available services:")
	for _, s := range services {
		fmt.Println("-", s)
	}
	return nil
}

func getServices() ([]string, error) {
	filePath := "docker/docker-compose.yml"
	data, err := os.ReadFile(filePath)
	if err != nil {
		return nil, fmt.Errorf("error reading docker-compose.yml: %w", err)
	}

	var compose struct {
		Services map[string]interface{} `yaml:"services"`
	}

	err = yaml.Unmarshal(data, &compose)
	if err != nil {
		return nil, fmt.Errorf("error unmarshaling docker-compose.yml: %w", err)
	}

	var serviceNames []string
	for name := range compose.Services {
		serviceNames = append(serviceNames, name)
	}

	return serviceNames, nil
}

func init() {
	EnvCmd.AddCommand(envServicesCmd)
	envServicesCmd.Flags().StringVar(&enableService, "enable", "", "Enable a service.")
	envServicesCmd.Flags().StringVar(&disableService, "disable", "", "Disable a service.")
}