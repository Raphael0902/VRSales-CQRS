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

// Init initializes the application.
func (c *Client) Init(fullName, email, password string) (*UserDto, error) {
	resp, err := c.Post("/api/users", &RegisterUserRequest{
		FullName: fullName,
		Email:    email,
		Password: password,
		Role:     "Admin",
	})
	if err != nil {
		return nil, err
	}

	if resp.StatusCode != 201 {
		body, _ := ReadBody(resp)
		return nil, fmt.Errorf("failed to initialize application: %s", body)
	}

	var createdUser UserDto
	if err := Decode(resp, &createdUser); err != nil {
		return nil, err
	}

	return &createdUser, nil
}