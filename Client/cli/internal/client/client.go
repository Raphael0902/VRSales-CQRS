package client

import (
	"bytes"
	"encoding/json"
	"fmt"
	"io"
	"net/http"
)

type Client struct {
	BaseURL    string
	HTTPClient *http.Client
}

type HealthStatus struct {
	Status  string `json:"status"`
	Message string `json:"message"`
}

type Permissions struct {
	Commands []string `json:"commands"`
	Queries  []string `json:"queries"`
	Egress   []string `json:"egress"`
}

func NewClient(baseURL string) (*Client, error) {
	return &Client{
		BaseURL:    baseURL,
		HTTPClient: &http.Client{},
	}, nil
}

func (c *Client) GetPluginPermissions(pluginId string) (*Permissions, error) {
	url := fmt.Sprintf("%s/api/v1/plugins/%s/permissions", c.BaseURL, pluginId)
	resp, err := c.HTTPClient.Get(url)
	if err != nil {
		return nil, err
	}
	defer resp.Body.Close()

	if resp.StatusCode != http.StatusOK {
		return nil, fmt.Errorf("API request failed with status code %d", resp.StatusCode)
	}

	var permissions Permissions
	err = json.NewDecoder(resp.Body).Decode(&permissions)
	if err != nil {
		return nil, err
	}

	return &permissions, nil
}

func (c *Client) ActivatePlugin(pluginId string) error {
	url := fmt.Sprintf("%s/api/v1/plugins/%s/activate", c.BaseURL, pluginId)
	req, err := http.NewRequest("POST", url, nil)
	if err != nil {
		return err
	}

	resp, err := c.HTTPClient.Do(req)
	if err != nil {
		return err
	}
	defer resp.Body.Close()

	if resp.StatusCode != http.StatusOK {
		return fmt.Errorf("API request failed with status code %d", resp.StatusCode)
	}

	return nil
}

// GetConnectors function remains for now, can be renamed to GetPlugins
func (c *Client) GetConnectors() ([]ConnectorDto, error) {
	url := fmt.Sprintf("%s/api/v1/connectors", c.BaseURL)
	resp, err := c.HTTPClient.Get(url)
	if err != nil {
		return nil, err
	}
	defer resp.Body.Close()

	if resp.StatusCode != http.StatusOK {
		return nil, fmt.Errorf("API request failed with status code %d", resp.StatusCode)
	}

	var connectors []ConnectorDto
	err = json.NewDecoder(resp.Body).Decode(&connectors)
	if err != nil {
		return nil, err
	}
	return connectors, nil
}

func (c *Client) Get(path string) (*http.Response, error) {
	url := fmt.Sprintf("%s%s", c.BaseURL, path)
	resp, err := c.HTTPClient.Get(url)
	if err != nil {
		return nil, err
	}
	return resp, nil
}

func (c *Client) Put(path string, body interface{}) (*http.Response, error) {
	url := fmt.Sprintf("%s%s", c.BaseURL, path)
	jsonBody, err := json.Marshal(body)
	if err != nil {
		return nil, err
	}
	req, err := http.NewRequest(http.MethodPut, url, bytes.NewBuffer(jsonBody))
	if err != nil {
		return nil, err
	}
	req.Header.Set("Content-Type", "application/json")
	return c.HTTPClient.Do(req)
}

func (c *Client) Delete(path string) (*http.Response, error) {
	url := fmt.Sprintf("%s%s", c.BaseURL, path)
	req, err := http.NewRequest(http.MethodDelete, url, nil)
	if err != nil {
		return nil, err
	}
	return c.HTTPClient.Do(req)
}

func (c *Client) Post(path string, body interface{}) (*http.Response, error) {
	url := fmt.Sprintf("%s%s", c.BaseURL, path)
	jsonBody, err := json.Marshal(body)
	if err != nil {
		return nil, err
	}
	resp, err := c.HTTPClient.Post(url, "application/json", bytes.NewBuffer(jsonBody))
	if err != nil {
		return nil, err
	}
	return resp, nil
}

func ReadBody(resp *http.Response) (string, error) {
	defer resp.Body.Close()
	body, err := io.ReadAll(resp.Body)
	if err != nil {
		return "", err
	}
	return string(body), nil
}

func Decode(resp *http.Response, v interface{}) error {
	defer resp.Body.Close()
	return json.NewDecoder(resp.Body).Decode(v)
}
