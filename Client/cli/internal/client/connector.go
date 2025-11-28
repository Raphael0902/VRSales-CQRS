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
package client

import (
	"fmt"
)

// ListConnectors lists all connectors.
func (c *Client) ListConnectors() ([]ConnectorDto, error) {
	resp, err := c.Get("/api/v1/connectors")
	if err != nil {
		return nil, err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return nil, fmt.Errorf("failed to list connectors: %s", body)
	}

	var connectors []ConnectorDto
	if err := Decode(resp, &connectors); err != nil {
		return nil, err
	}

	return connectors, nil
}

// GetConnector gets a connector by name.
func (c *Client) GetConnector(name string) (*ConnectorDto, error) {
	resp, err := c.Get(fmt.Sprintf("/api/v1/connectors/%s", name))
	if err != nil {
		return nil, err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return nil, fmt.Errorf("failed to get connector: %s", body)
	}

	var connector ConnectorDto
	if err := Decode(resp, &connector); err != nil {
		return nil, err
	}

	return &connector, nil
}

// ActivateConnector activates a connector.
func (c *Client) ActivateConnector(name string) error {
	resp, err := c.Post(fmt.Sprintf("/api/v1/connectors/%s/activate", name), nil)
	if err != nil {
		return err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return fmt.Errorf("failed to activate connector: %s", body)
	}

	return nil
}

// DeactivateConnector deactivates a connector.
func (c *Client) DeactivateConnector(name string) error {
	resp, err := c.Post(fmt.Sprintf("/api/v1/connectors/%s/deactivate", name), nil)
	if err != nil {
		return err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return fmt.Errorf("failed to deactivate connector: %s", body)
	}

	return nil
}

// GetConnectorHealth gets the health of a connector.
func (c *Client) GetConnectorHealth(name string) (string, error) {
	resp, err := c.Get(fmt.Sprintf("/api/v1/connectors/%s/health", name))
	if err != nil {
		return "", err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return "", fmt.Errorf("failed to get connector health: %s", body)
	}

	return ReadBody(resp)
}