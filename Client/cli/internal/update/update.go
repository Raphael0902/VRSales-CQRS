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
	"io"
	"net/http"
	"storia-cli/internal/config"
	"strings"
	"sync"
	"time"

	"github.com/Masterminds/semver/v3"
	"github.com/pterm/pterm"
	"github.com/tidwall/gjson"
)

const (
	githubRepoOwner = "phkaiser13"
	githubRepoName  = "Storia-LITE"
)

var (
	updateCheckOnce sync.Once
)

// CheckForUpdates checks for new CLI versions on GitHub.
// It runs in the background and only once per CLI execution.
func CheckForUpdates(currentVersion string) {
	updateCheckOnce.Do(func() {
		cfg, err := config.LoadConfig()
		if err != nil || !cfg.AutoUpdate {
			return // Don't check if disabled or config error
		}

		// Don't check for updates if the current version is not set (e.g., in development)
		if currentVersion == "" || currentVersion == "dev" {
			return
		}

		// Run the check in a goroutine to not block the main command
		go func() {
			releaseURL := "https://api.github.com/repos/" + githubRepoOwner + "/" + githubRepoName + "/releases"
			client := &http.Client{Timeout: 5 * time.Second} // Increased timeout for potentially larger response
			resp, err := client.Get(releaseURL)
			if err != nil {
				return // Silently fail on network error
			}
			defer resp.Body.Close()

			if resp.StatusCode != http.StatusOK {
				return // Silently fail on non-200 status
			}

			body, err := io.ReadAll(resp.Body)
			if err != nil {
				return
			}

			var latestVersionSemVer *semver.Version

			releases := gjson.ParseBytes(body).Array()
			for _, release := range releases {
				if release.Get("prerelease").Bool() || release.Get("draft").Bool() {
					continue
				}

				tagName := release.Get("tag_name").String()
				if tagName == "" {
					continue
				}

				ver, err := semver.NewVersion(strings.TrimPrefix(tagName, "v"))
				if err != nil {
					continue // Ignore tags that are not valid semantic versions
				}

				if latestVersionSemVer == nil || ver.GreaterThan(latestVersionSemVer) {
					latestVersionSemVer = ver
				}
			}

			if latestVersionSemVer == nil {
				return // No stable release found
			}

			latestVersionStr := latestVersionSemVer.String()
			currentVersionSemVer, err := semver.NewVersion(currentVersion)
			if err != nil {
				return // Cannot parse current version
			}

			if latestVersionSemVer.GreaterThan(currentVersionSemVer) {
				pterm.Warning.Printf(
					"A new version of Storia CLI is available: %s (current: %s)",
					pterm.LightYellow(latestVersionStr),
					pterm.LightYellow(currentVersion),
				)
				pterm.Info.Println("To update, run: ", pterm.LightCyan("storia update"))
			}
		}()
	})
}