# Apache Reverse Proxy Configuration Template

This directory contains a template configuration for using Apache as a reverse proxy for a backend API.

## `storia.conf`

This file is a template and **must be configured** before use. It is designed to be included in your main Apache configuration (e.g., in `sites-available` or `conf.d`).

### How to Use

1.  **Copy the File**: Copy `storia.conf` to your Apache configuration directory (e.g., `/etc/apache2/sites-available/your-api.conf`).
2.  **Edit the Configuration**: Open the copied file and replace the placeholder values marked with `TODO:` comments.
    *   `your-api.your-domain.com`: Your public domain name.
    *   `/your-api-prefix`: The public URL path that should route to the API.
    *   `http://backend-api-hostname:8080/`: The internal address of your backend API service.
3.  **Enable Site and Modules**: Enable the necessary Apache modules and the new site configuration. On Debian/Ubuntu-based systems, you can use the following commands:

    ```bash
    # Enable required modules
    sudo a2enmod proxy proxy_http rewrite headers ssl

    # Enable the site
    sudo a2ensite your-api.conf

    # Test the configuration and restart Apache
    sudo apache2ctl configtest
    sudo systemctl restart apache2
    ```

### Features

- **Reverse Proxy**: Forwards requests from a public URL prefix to a backend service.
- **URL Rewriting**: Strips the public prefix from the URL path before passing it to the backend.
- **Root Redirect**: Redirects the root domain to the API's documentation page.
- **Header Forwarding**: Passes essential headers to the backend for proper request handling.
- **SSL Ready**: Includes a commented-out section for enabling HTTPS, which is highly recommended for production.
