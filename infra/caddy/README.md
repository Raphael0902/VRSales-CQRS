# Caddy Reverse Proxy Configuration Template

This directory contains a template configuration for using [Caddy](https://caddyserver.com/) as a reverse proxy for a backend API.

## `Caddyfile`

This `Caddyfile` is a template and **must be configured** before use. It is designed to be simple, readable, and powerful.

### How to Use

1.  **Edit the Configuration**: Open the `Caddyfile` and replace the placeholder values marked with `TODO:` comments.
    *   `your-api.your-domain.com`: Your public domain name.
    *   `/your-api-prefix/*`: The public URL path that should route to the API.
    *   `backend-api-hostname:8080`: The internal address of your backend API service.
2.  **Run Caddy**: The easiest way to run Caddy is via Docker. You can adapt the following `docker-compose.yml` example:

    ```yaml
    # Example docker-compose.yml
    services:
      caddy:
        image: caddy:latest
        restart: unless-stopped
        ports:
          - "80:80"
          - "443:443"
          - "443:443/udp" # For HTTP/3
        volumes:
          # Mount your configured Caddyfile
          - ./Caddyfile:/etc/caddy/Caddyfile
          # Caddy needs persistent storage for certificates
          - caddy_data:/data
          - caddy_config:/config

    volumes:
      caddy_data:
      caddy_config:
    ```
    Then, run `docker-compose up -d`.

### Features

- **Automatic HTTPS**: Caddy automatically provisions and renews SSL/TLS certificates for any public domain.
- **Reverse Proxy**: Forwards requests from a public URL prefix to a backend service.
- **URL Rewriting**: The `handle_path` directive efficiently strips the public prefix before proxying.
- **Root Redirect**: Redirects the root domain to the API's documentation page.
- **Modern & Secure**: Supports HTTP/2 and HTTP/3 by default and manages headers securely.
