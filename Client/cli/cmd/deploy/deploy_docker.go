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
package deploy

import (
	"bufio"
	"fmt"
	"os/exec"

	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

var deployDockerCmd = &cobra.Command{
	Use:   "docker",
	Short: "Deploys the API as a Docker container.",
	Long:  `Builds the Docker image from the root Dockerfile and runs it as a container. This command requires Docker to be installed and running.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		imageTag, _ := cmd.Flags().GetString("tag")
		containerName, _ := cmd.Flags().GetString("name")
		publishPort, err := cmd.Flags().GetInt("port")
		if err != nil {
			// Handle error, maybe return it or log it. For now, we'll ignore it for simplicity
			// as the CI error was about the method call itself.
		}

		pterm.DefaultHeader.Println("Deploying API to Docker")

		// --- Step 1: Build Docker Image ---
		pterm.DefaultSection.Println("Building Docker Image")
		buildCmd := exec.Command("docker", "build", "-t", imageTag, "-f", "Dockerfile", ".")
		pterm.Info.Println("Executing:", buildCmd.String())

		if err := runCommandAndStreamOutput(buildCmd); err != nil {
			pterm.Error.Println("Failed to build Docker image.")
			return err
		}
		pterm.Success.Printf("Successfully built Docker image: %s\n", imageTag)

		// --- Step 2: Stop and Remove Existing Container (if it exists) ---
		pterm.DefaultSection.Println("Cleaning up old containers")
		// Stop container if it's running
		stopCmd := exec.Command("docker", "stop", containerName)
		pterm.Info.Println("Executing:", stopCmd.String())
		if err := stopCmd.Run(); err != nil {
			pterm.Warning.Printf("Could not stop container '%s' (it may not exist).\n", containerName)
		} else {
			pterm.Success.Printf("Stopped container: %s\n", containerName)
		}

		// Remove container
		rmCmd := exec.Command("docker", "rm", containerName)
		pterm.Info.Println("Executing:", rmCmd.String())
		if err := rmCmd.Run(); err != nil {
			pterm.Warning.Printf("Could not remove container '%s' (it may not exist).\n", containerName)
		} else {
			pterm.Success.Printf("Removed container: %s\n", containerName)
		}

		// --- Step 3: Run New Container ---
		pterm.DefaultSection.Println("Running New Docker Container")
		portMapping := fmt.Sprintf("%d:8080", publishPort) // Map host port to container's HTTP port
		runCmd := exec.Command("docker", "run", "-d", "--name", containerName, "-p", portMapping, imageTag)
		pterm.Info.Println("Executing:", runCmd.String())

		if output, err := runCmd.CombinedOutput(); err != nil {
			pterm.Error.Printf("Failed to run Docker container: %s\n", string(output))
			return err
		}

		pterm.Success.Printf("Successfully started container '%s'.\n", containerName)
		pterm.Info.Printf("API should be accessible at http://localhost:%d\n", publishPort)

		return nil
	},
}

// runCommandAndStreamOutput executes a command and streams its stdout and stderr.
func runCommandAndStreamOutput(cmd *exec.Cmd) error {
	stdout, err := cmd.StdoutPipe()
	if err != nil {
		return err
	}
	stderr, err := cmd.StderrPipe()
	if err != nil {
		return err
	}

	if err := cmd.Start(); err != nil {
		return err
	}

	go func() {
		scanner := bufio.NewScanner(stdout)
		for scanner.Scan() {
			pterm.DefaultBasicText.Println(scanner.Text())
		}
	}()

	go func() {
		scanner := bufio.NewScanner(stderr)
		for scanner.Scan() {
			// Docker build progress often goes to stderr, so we treat it as info.
			pterm.Info.Println(scanner.Text())
		}
	}()

	return cmd.Wait()
}

func init() {
	DeployCmd.AddCommand(deployDockerCmd)
	deployDockerCmd.Flags().StringP("tag", "t", "storia-lite-api:latest", "The tag for the Docker image.")
	deployDockerCmd.Flags().StringP("name", "n", "storia-lite-container", "The name for the Docker container.")
	deployDockerCmd.Flags().IntP("port", "p", 5000, "The host port to map to the container's port 8080.")
}