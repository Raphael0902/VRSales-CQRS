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

var envConfigurePrometheusCmd = &cobra.Command{
	Use:   "configure-prometheus [target]",
	Short: "Configures the Prometheus scrape target for the API.",
	Long:  `Configures the Prometheus scrape target for the API in the prometheus.yml file. The target should be in the format 'hostname:port'.`,
	Args:  cobra.ExactArgs(1),
	RunE: func(cmd *cobra.Command, args []string) error {
		target := args[0]
		filePath := "prometheus.yml"

		data, err := os.ReadFile(filePath)
		if err != nil {
			return fmt.Errorf("error reading prometheus.yml: %w", err)
		}

		var root yaml.Node
		if err := yaml.Unmarshal(data, &root); err != nil {
			return fmt.Errorf("error unmarshaling prometheus.yml: %w", err)
		}

		// Navigate down the YAML tree: root -> scrape_configs
		scrapeConfigsNode, err := env.FindMappingNode(root.Content[0], "scrape_configs")
		if err != nil {
			return err
		}
		if scrapeConfigsNode.Kind != yaml.SequenceNode {
			return fmt.Errorf("'scrape_configs' is not a sequence")
		}

		// Find the correct job in the scrape_configs sequence
		var apiJobNode *yaml.Node
		for _, jobNode := range scrapeConfigsNode.Content {
			jobNameNode, err := env.FindMappingNode(jobNode, "job_name")
			if err != nil {
				continue // Not a valid job definition, skip
			}
			if jobNameNode.Value == "storia-lite-api" {
				apiJobNode = jobNode
				break
			}
		}
		if apiJobNode == nil {
			return fmt.Errorf("could not find 'storia-lite-api' job in prometheus.yml")
		}

		// Navigate down: job -> static_configs
		staticConfigsNode, err := env.FindMappingNode(apiJobNode, "static_configs")
		if err != nil {
			return err
		}
		if staticConfigsNode.Kind != yaml.SequenceNode {
			return fmt.Errorf("'static_configs' is not a sequence")
		}

		// Navigate down: static_configs[0] -> targets
		targetsNode, err := env.FindMappingNode(staticConfigsNode.Content[0], "targets")
		if err != nil {
			return err
		}
		if targetsNode.Kind != yaml.SequenceNode {
			return fmt.Errorf("'targets' is not a sequence")
		}

		// Update the first target in the sequence
		if len(targetsNode.Content) == 0 {
			// If no targets exist, create one
			targetsNode.Content = append(targetsNode.Content, &yaml.Node{Kind: yaml.ScalarNode, Value: target})
		} else {
			targetsNode.Content[0].Value = target
		}

		// Write the modified YAML back to the file
		file, err := os.Create(filePath)
		if err != nil {
			return fmt.Errorf("error opening prometheus.yml for writing: %w", err)
		}
		defer file.Close()

		encoder := yaml.NewEncoder(file)
		encoder.SetIndent(2)
		if err := encoder.Encode(&root); err != nil {
			return fmt.Errorf("error writing to prometheus.yml: %w", err)
		}

		fmt.Printf("Successfully set Prometheus target to %s\n", target)
		return nil
	},
}

func init() {
	EnvCmd.AddCommand(envConfigurePrometheusCmd)
}