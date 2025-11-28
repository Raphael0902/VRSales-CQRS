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

// CreateUser creates a new user.
func (c *Client) CreateUser(user *RegisterUserRequest) (*UserDto, error) {
	resp, err := c.Post("/api/users", user)
	if err != nil {
		return nil, err
	}

	if resp.StatusCode != 201 {
		body, _ := ReadBody(resp)
		return nil, fmt.Errorf("failed to create user: %s", body)
	}

	var createdUser UserDto
	if err := Decode(resp, &createdUser); err != nil {
		return nil, err
	}

	return &createdUser, nil
}

// ListUsers lists all users.
func (c *Client) ListUsers() (*PagedResultUser, error) {
	resp, err := c.Get("/api/users")
	if err != nil {
		return nil, err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return nil, fmt.Errorf("failed to list users: %s", body)
	}

	var users PagedResultUser
	if err := Decode(resp, &users); err != nil {
		return nil, err
	}

	return &users, nil
}

// UpdateUser updates a user.
func (c *Client) UpdateUser(id string, user *UpdateUserRequest) (*UserDto, error) {
	resp, err := c.Put(fmt.Sprintf("/api/users/%s", id), user)
	if err != nil {
		return nil, err
	}

	if resp.StatusCode != 200 {
		body, _ := ReadBody(resp)
		return nil, fmt.Errorf("failed to update user: %s", body)
	}

	var updatedUser UserDto
	if err := Decode(resp, &updatedUser); err != nil {
		return nil, err
	}

	return &updatedUser, nil
}

// DeleteUser deletes a user.
func (c *Client) DeleteUser(id string) error {
	resp, err := c.Delete(fmt.Sprintf("/api/users/%s", id))
	if err != nil {
		return err
	}

	if resp.StatusCode != 204 {
		body, _ := ReadBody(resp)
		return fmt.Errorf("failed to delete user: %s", body)
	}

	return nil
}