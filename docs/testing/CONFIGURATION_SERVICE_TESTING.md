# ConfigurationService – Postman Testing Guide

## Prerequisites

- .NET SDK installed (same major version as the service targets).
- Local database accessible; connection string configured for ConfigurationService.
- Postman environment variable: `config_baseUrl` – base URL for ConfigurationService.API (e.g. `https://localhost:5001`).

## Running the service locally

```bash
cd Microservices/ConfigurationService/ConfigurationService.API
dotnet run
```

Note the URL in the console or in `Properties/launchSettings.json` and set `config_baseUrl` in Postman.

**Swagger UI:** `{{config_baseUrl}}/swagger`

---

## Postman tests

Base path: `{{config_baseUrl}}/api/v1`

### 1. Health check

- **Method:** `GET`
- **URL:** `{{config_baseUrl}}/api/v1/configurations/health`

**200 OK:**

```json
{
  "status": "healthy",
  "service": "configuration",
  "timestamp": "2026-03-10T12:34:56.789Z"
}
```

### 2. Resolve tenant configuration

#### Option A – POST with JSON body

- **Method:** `POST`
- **URL:** `{{config_baseUrl}}/api/v1/configurations/resolve`
- **Headers:** `Content-Type: application/json`
- **Body (raw JSON):**

```json
{
  "activationKey": "YOUR_ACTIVATION_KEY",
  "siteUrl": "https://tenant.example.com"
}
```

#### Option B – GET/POST with headers

- **Method:** `GET` or `POST`
- **URL:** `{{config_baseUrl}}/api/v1/configurations/resolve`
- **Headers:**
  - `activation_key: YOUR_ACTIVATION_KEY`
  - `site_url: https://tenant.example.com`

**Successful 200 response:**

```json
{
  "isValid": true,
  "configuration": {
    "configurationId": 123,
    "siteName": "Tenant Name",
    "siteUrl": "https://tenant.example.com",
    "isActive": true,
    "isExpired": false,
    "canBeUsed": true
  },
  "errorMessage": null
}
```

**401 Unauthorized** (missing or invalid credentials):

```json
{
  "error": "activation_key and site_url are required (from body or headers)"
}
```

or

```json
{
  "error": "Invalid activation key or site URL, or configuration is inactive/expired"
}
```

### 3. Get configuration by ID

- **Method:** `GET`
- **URL:** `{{config_baseUrl}}/api/v1/configurations/123`

**200 OK:** single configuration object.

**404 NotFound:**

```json
{
  "error": "Configuration not found or inactive"
}
```

### 4. Validate tenant credentials (boolean only)

- **Method:** `POST`
- **URL:** `{{config_baseUrl}}/api/v1/configurations/validate`
- **Headers:** `Content-Type: application/json`
- **Body:**

```json
{
  "activationKey": "YOUR_ACTIVATION_KEY",
  "siteUrl": "https://tenant.example.com"
}
```

**200 OK:**

```json
{
  "isValid": true
}
```

### 5. Activate configuration

- **Method:** `POST`
- **URL:** `{{config_baseUrl}}/api/v1/configurations/activation`
- **Headers:** `Content-Type: application/json`
- **Body:**

```json
{
  "activationKey": "YOUR_ACTIVATION_KEY",
  "siteUrl": "https://tenant.example.com"
}
```

**200 OK** (legacy format):

```json
{
  "status": "success",
  "message": [],
  "errors": [],
  "data": {
    "configurationId": 123,
    "siteName": "Tenant Name",
    "siteUrl": "https://tenant.example.com"
  },
  "userData": null
}
```

### 6. Add page (touch ActiveDate)

- **Method:** `POST`
- **URL:** `{{config_baseUrl}}/api/v1/pages`
- **Headers:** `Content-Type: application/json`
- **Body:**

```json
{
  "activationKey": "YOUR_ACTIVATION_KEY",
  "siteUrl": "https://tenant.example.com"
}
```

**200 OK:**

```json
{
  "status": "success",
  "message": [],
  "errors": [],
  "data": {}
}
```

### 7. Check activation key

- **Method:** `GET`
- **URL:** `{{config_baseUrl}}/api/v1/configurations/check-key`
- **Headers:**
  - `activation_key: YOUR_ACTIVATION_KEY`
  - Optionally `site_url: https://tenant.example.com`

**401 Unauthorized** (missing/invalid key):

```json
{
  "status": "failed",
  "message": "Plugin key is not valid please contact administrator",
  "errors": [],
  "data": null
}
```

**200 OK:**

```json
{
  "status": "success",
  "message": "",
  "errors": [],
  "data": {
    "configurationId": 123,
    "siteName": "Tenant Name",
    "siteUrl": "https://tenant.example.com"
  },
  "userData": null
}
```

---

## Quick sanity checklist

- `GET {{config_baseUrl}}/health` returns 200.
- Known valid `activationKey` + `siteUrl` resolve via `/configurations/resolve`.
- Invalid combinations return 401 with `ErrorResponse` or legacy failure model.
