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
package events

import (
	"github.com/pterm/pterm"
	"github.com/spf13/cobra"
)

func init() {
	EventsCmd.AddCommand(eventsReplayCmd)
	eventsReplayCmd.Flags().StringP("aggregate", "a", "", "The ID of the aggregate to replay")
	eventsReplayCmd.MarkFlagRequired("aggregate")
}

var eventsReplayCmd = &cobra.Command{
	Use:   "replay",
	Short: "Replays the events for a specific aggregate",
	Long:  `Connects to the event store, retrieves all domain events for a given aggregate ID, and re-publishes them to the message bus. This is a powerful tool for debugging and testing.`,
	RunE: func(cmd *cobra.Command, args []string) error {
		pterm.Warning.Println("Event replay is not yet fully implemented.")
		pterm.Info.Println("This command will eventually connect to the event store and re-publish events.")
		aggregateId, _ := cmd.Flags().GetString("aggregate")
		pterm.Success.Printf("Events for aggregate '%s' will be replayed.\n", aggregateId)
		return nil
	},
}