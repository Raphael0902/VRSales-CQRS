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

	"github.com/joho/godotenv"
	"github.com/pterm/pterm"
	"gopkg.in/yaml.v3"
)

// SetConfig updates a key-value pair in the .env file.
func SetConfig(key, value string) {
	envFile := ".env"
	envMap, err := godotenv.Read(envFile)
	if err != nil {
		// If the file doesn't exist, create it.
		if os.IsNotExist(err) {
			envMap = make(map[string]string)
		} else {
			pterm.Error.Printf("Failed to read .env file: %v\n", err)
			return
		}
	}

	envMap[key] = value

	err = godotenv.Write(envMap, envFile)
	if err != nil {
		pterm.Error.Printf("Failed to write to .env file: %v\n", err)
	}
}

// ToggleService enables or disables a service in the docker-compose.yml file by commenting or uncommenting it.
func ToggleService(serviceName string, enable bool) error {
	filePath := "docker/docker-compose.yml"
	data, err := os.ReadFile(filePath)
	if err != nil {
		return fmt.Errorf("error reading docker-compose.yml: %w", err)
	}

	var root yaml.Node
	err = yaml.Unmarshal(data, &root)
	if err != nil {
		return fmt.Errorf("error unmarshaling docker-compose.yml: %w", err)
	}

	servicesNode, err := FindMappingNode(root.Content[0], "services")
	if err != nil {
		return err
	}

	// The service name is a key, its definition is the value.
	// We need to find the key node to comment it out.
	var serviceKeyNode *yaml.Node
	for i, node := range servicesNode.Content {
		if node.Value == serviceName && i%2 == 0 { // Key nodes are at even indices
			serviceKeyNode = node
			break
		}
	}

	if serviceKeyNode == nil {
		return fmt.Errorf("service '%s' not found in docker-compose.yml", serviceName)
	}

	if enable {
		// To enable, we remove the comment from the service key.
		// A more robust implementation would uncomment the whole block,
		// but for now, we assume the block is commented via the key.
		if serviceKeyNode.HeadComment != "" {
			serviceKeyNode.HeadComment = ""
		}
	} else {
		// To disable, we comment out the service key.
		if serviceKeyNode.HeadComment == "" {
			serviceKeyNode.HeadComment = "#"
		}
	}

	file, err := os.Create(filePath)
	if err != nil {
		return fmt.Errorf("error opening docker-compose.yml for writing: %w", err)
	}
	defer file.Close()

	encoder := yaml.NewEncoder(file)
	encoder.SetIndent(2)
	err = encoder.Encode(&root)
	if err != nil {
		return fmt.Errorf("error writing to docker-compose.yml: %w", err)
	}

	action := "enabled"
	if !enable {
		action = "disabled"
	}
	fmt.Printf("Successfully %s service: %s\n", action, serviceName)
	return nil
}

// FindMappingNode traverses a YAML node and finds a child mapping node with the given key.
func FindMappingNode(node *yaml.Node, key string) (*yaml.Node, error) {
	if node.Kind != yaml.MappingNode {
		return nil, fmt.Errorf("expected a mapping node, got %v", node.Kind)
	}
	for i := 0; i < len(node.Content); i += 2 {
		if node.Content[i].Value == key {
			return node.Content[i+1], nil
		}
	}
	return nil, fmt.Errorf("key '%s' not found in mapping node", key)
}