# NGINX Reverse Proxy Configuration Template

This directory contains a template configuration for using NGINX as a reverse proxy for a backend API.

## `nginx.conf`

This file is a template and **must be configured** before use. It is designed to be a starting point for a production-ready setup.

### How to Use

1.  **Copy the File**: Copy or mount this `nginx.conf` file into your NGINX configuration directory (e.g., `/etc/nginx/nginx.conf` or `/etc/nginx/conf.d/default.conf`).
2.  **Edit the Configuration**: Open the file and replace the placeholder values marked with `TODO:` comments.
    *   `<API_SERVICE_NAME>:<PORT>`: The internal network address of your backend API service (e.g., `api-container:8080` or `localhost:5000`).
    *   `<YOUR_DOMAIN>`: Your public domain name (e.g., `api.example.com`).
    *   `/<API_PATH_PREFIX>/`: The public URL path that should route to your API (e.g., `/api/v1/`).
3.  **Test and Reload NGINX**: After saving your changes, test the configuration and reload NGINX to apply them.

    ```bash
    # Test the NGINX configuration for syntax errors
    sudo nginx -t

    # If the test is successful, reload NGINX
    sudo nginx -s reload
    ```

### Features

- **Reverse Proxy**: Forwards requests from a public domain and path to a backend service.
- **URL Rewriting**: Strips a defined prefix from the URL path, allowing for cleaner routes in your backend application.
- **Root Redirect**: Redirects visitors from the root domain to your API's documentation (e.g., a Swagger UI page).
- **Header Forwarding**: Passes essential headers (`Host`, `X-Real-IP`, etc.) so the backend application can correctly identify the client and requested URL.
- **SSL Ready**: Includes a commented-out section for enabling HTTPS, which is critical for production environments.
