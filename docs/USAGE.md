# Usage Guide

This guide provides examples of how to use the StorIA-Lite API and Command-Line Interface (CLI). For installation and setup instructions, please see [INSTALL.md](INSTALL.md).

## 1. Using the API

The StorIA-Lite API is a RESTful service. You can interact with it using any HTTP client, such as `curl`, Postman, or by writing your own client application. The default base URL for a local development server is `https://localhost:7185`.

### Authentication

Most endpoints require authentication. The first step is to register a user and log in to get a JSON Web Token (JWT).

**Register a new user:**
```http
POST /api/users/register
Content-Type: application/json

{
  "username": "admin",
  "email": "admin@example.com",
  "password": "YourStrongPassword123!",
  "firstName": "Admin",
  "lastName": "User"
}
```

**Log in to get a JWT:**
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "YourStrongPassword123!"
}
```

The response will contain a `token`. You must include this token in the `Authorization` header for subsequent requests.
```
Authorization: Bearer <your-jwt-token>
```

### Example: Creating a Sales Order

This example assumes you have an accepted quote.

**Request:**
```http
POST /api/salesorders
Content-Type: application/json
Authorization: Bearer <your-jwt-token>

{
  "quoteId": "a1b2c3d4-e5f6-a7b8-c9d0-e1f2a3b4c5d6"
}
```

**Response:** (`202 Accepted`)
The system accepts the command for processing. The sales order will be created asynchronously.

### Example: Querying Data

**Get a paged list of users:**
```http
GET /api/users?pageNumber=1&pageSize=10
Authorization: Bearer <your-jwt-token>
```

**Response:**
```json
{
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 1,
  "data": [
    {
      "id": "...",
      "username": "admin",
      "email": "admin@example.com",
      "firstName": "Admin",
      "lastName": "User"
    }
  ]
}
```

## 2. Using the CLI

The StorIA-Lite CLI provides a convenient way to interact with the API from your terminal.

### Configuration

Before using the CLI, you must log in. This command authenticates with the API and saves your credentials locally in `~/.storia/credentials.json`.

```bash
./cli login -u admin -p YourStrongPassword123! --url https://localhost:7185
```
*You only need to do this once.*

### Example Commands

Once logged in, you can use the various CLI commands.

**Get the API server version:**
```bash
./cli system version
```
**Output:**
```
API Version: 1.0.0
```

**Deploy the API using Docker:**
This command automates the process of building the API's Docker image and running it as a container.
```bash
./cli deploy docker
```
This is useful for quickly setting up a local or test instance of the API.

**View command help:**
Each command has a `--help` flag that provides more information about its usage and available flags.
```bash
./cli deploy --help
```

For more details on a specific command, always use the `--help` flag. As the CLI develops, more commands will be added to manage different aspects of the system.