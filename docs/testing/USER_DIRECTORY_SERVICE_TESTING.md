# UserDirectoryService – Postman Testing Guide

## Prerequisites

- .NET SDK installed (same major version as the service targets).
- Local database accessible; connection string configured for UserDirectoryService.
- Postman environment variable: `userdir_baseUrl` – base URL for UserDirectoryService.API (e.g. `https://localhost:5003`).

## Running the service locally

```bash
cd Microservices/UserDirectoryService/UserDirectoryService.API
dotnet run
```

Note the URL in the console or in `Properties/launchSettings.json` and set `userdir_baseUrl` in Postman.

**Swagger UI:** `{{userdir_baseUrl}}/swagger`

---

## Postman tests

Base path: `{{userdir_baseUrl}}/api/v1/agents`

### 1. Get agents by configuration ID

- **Method:** `GET`
- **URL:** `{{userdir_baseUrl}}/api/v1/agents?configurationId=123&orderByTitle=true&orderAZRetail=false`

**200 OK:** array of `AgentDto`.

**400 Bad Request:**

```json
{
  "error": "configurationId is required"
}
```

### 2. Get agents for a child site

- **Method:** `GET`
- **URL:** `{{userdir_baseUrl}}/api/v1/agents/child-site?configurationId=123&userTypeId=2&limit=10&rikiSuperAdmin=true`

**200 OK** (`GetAgentsByChildSiteResponse`):

```json
{
  "agents": [],
  "superAdmin": null
}
```

**400 Bad Request:**

```json
{
  "error": "configurationId is required"
}
```

### 3. Get agent by username

- **Method:** `GET`
- **URL:** `{{userdir_baseUrl}}/api/v1/agents/by-username/john.doe`

**200 OK:** single `AgentDto`.

**400 Bad Request:**

```json
{
  "error": "username is required"
}
```

**404 Not Found:**

```json
{
  "error": "Agent not found"
}
```

### 4. Get multiple agents by IDs

- **Method:** `POST`
- **URL:** `{{userdir_baseUrl}}/api/v1/agents/by-ids`
- **Headers:** `Content-Type: application/json`
- **Body:**

```json
{
  "userIds": [1, 2, 3]
}
```

**200 OK:** array of `AgentDto`. If `userIds` is empty, returns `[]`.

### 5. Get admin user IDs

- **Method:** `GET`
- **URL:** `{{userdir_baseUrl}}/api/v1/agents/admin-ids?configurationId=123`

**200 OK:** array of integers.

**400 Bad Request:**

```json
{
  "error": "configurationId is required"
}
```

### 6. Get recently modified user IDs

- **Method:** `GET`
- **URL:** `{{userdir_baseUrl}}/api/v1/agents/recently-modified?sinceMinutes=5`

**200 OK:** array of integers (user IDs modified in the last N minutes).

---

## Quick sanity checklist

- `GET {{userdir_baseUrl}}/health` returns 200.
- `configurationId` and username validations return 400/404 with `ErrorResponse`.
- Collections (agents, admin IDs, recently-modified) return expected data for test configurations.
