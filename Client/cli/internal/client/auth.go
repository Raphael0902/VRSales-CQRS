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

// Login performs a login request.
func (c *Client) Login(email, password string) (*AuthResult, error) {
	resp, err := c.Post("/api/auth/login", &LoginRequest{
		Email:    email,
		Password: password,
	})
	if err != nil {
		return nil, err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return nil, fmt.Errorf("failed to login: %s", body)
	}

	var authResult AuthResult
	if err := Decode(resp, &authResult); err != nil {
		return nil, err
	}

	return &authResult, nil
}