package tui

import (
	"encoding/json"
	"os"
	"path/filepath"
)

const (
	configDirName  = ".storia-cli"
	configFileName = "config.json"
)

// Config holds the application's configuration.
type Config struct {
	APIBaseURL string `json:"api_base_url"`
}

// getConfigPath returns the full path to the configuration file.
func getConfigPath() (string, error) {
	homeDir, err := os.UserHomeDir()
	if err != nil {
		return "", err
	}
	configDir := filepath.Join(homeDir, configDirName)
	return filepath.Join(configDir, configFileName), nil
}

// loadConfig loads the configuration from the file.
// If the file doesn't exist, it returns a default config.
func loadConfig() (Config, error) {
	configPath, err := getConfigPath()
	if err != nil {
		return Config{}, err
	}

	data, err := os.ReadFile(configPath)
	if err != nil {
		if os.IsNotExist(err) {
			// Return default config if file does not exist
			return Config{APIBaseURL: "http://localhost:5000"}, nil
		}
		return Config{}, err
	}

	var cfg Config
	if err := json.Unmarshal(data, &cfg); err != nil {
		return Config{}, err
	}
	return cfg, nil
}

// saveConfig saves the configuration to the file.
func saveConfig(cfg Config) error {
	configPath, err := getConfigPath()
	if err != nil {
		return err
	}

	configDir := filepath.Dir(configPath)
	if err := os.MkdirAll(configDir, os.ModePerm); err != nil {
		return err
	}

	data, err := json.MarshalIndent(cfg, "", "  ")
	if err != nil {
		return err
	}

	return os.WriteFile(configPath, data, 0644)
}
