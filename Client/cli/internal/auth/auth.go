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
package auth

import (
	"encoding/json"
	"fmt"
	"os"
	"path/filepath"
)

const credentialsFile = "credentials.json"
const configDirName = ".storia"

// TokenCache defines the structure for storing auth tokens.
type TokenCache struct {
	AccessToken  string `json:"access_token"`
	RefreshToken string `json:"refresh_token"`
}

// GetConfigDir returns the absolute path to the configuration directory.
func GetConfigDir() (string, error) {
	home, err := os.UserHomeDir()
	if err != nil {
		return "", fmt.Errorf("could not get user home directory: %w", err)
	}
	return filepath.Join(home, configDirName), nil
}

// SaveTokens saves the authentication tokens to the credentials file.
func SaveTokens(tokens *TokenCache) error {
	configDir, err := GetConfigDir()
	if err != nil {
		return err
	}

	// Ensure the directory exists.
	if err := os.MkdirAll(configDir, 0700); err != nil {
		return fmt.Errorf("failed to create config directory: %w", err)
	}

	filePath := filepath.Join(configDir, credentialsFile)
	data, err := json.MarshalIndent(tokens, "", "  ")
	if err != nil {
		return fmt.Errorf("failed to serialize tokens: %w", err)
	}

	// Write with permissions that only the current user can read/write.
	if err := os.WriteFile(filePath, data, 0600); err != nil {
		return fmt.Errorf("failed to write credentials file: %w", err)
	}
	return nil
}

// LoadTokens loads the authentication tokens from the credentials file.
func LoadTokens() (*TokenCache, error) {
	configDir, err := GetConfigDir()
	if err != nil {
		return nil, err
	}
	filePath := filepath.Join(configDir, credentialsFile)

	data, err := os.ReadFile(filePath)
	if err != nil {
		if os.IsNotExist(err) {
			return nil, fmt.Errorf("credentials file not found. Please run 'storia-cli login'")
		}
		return nil, fmt.Errorf("failed to read credentials file: %w", err)
	}

	var tokens TokenCache
	if err := json.Unmarshal(data, &tokens); err != nil {
		return nil, fmt.Errorf("failed to parse credentials file: %w", err)
	}

	if tokens.AccessToken == "" {
		return nil, fmt.Errorf("access token is missing. Please run 'storia-cli login' again")
	}

	return &tokens, nil
}

// ReadAuthToken is a convenience function to load tokens and return only the access token.
func ReadAuthToken() (string, error) {
	tokens, err := LoadTokens()
	if err != nil {
		return "", err
	}
	return tokens.AccessToken, nil
}