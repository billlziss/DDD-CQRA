# Microservices API Documentation

This folder contains comprehensive API documentation for all microservices, designed for testing with Postman and other API clients.

## Available Services

- **[ContentService API](./CONTENT_SERVICE_API.md)** - Content management, insights, newsletters, and static data
- **[AuthService API](./AUTH_SERVICE_API.md)** - Authentication, user management, tenant resolution, password/OTP management
- **[DocumentService API](./DOCUMENT_SERVICE_API.md)** - Agreements, document vault, PDF extraction, maintenance
- **[ApiKeyService API](./API_KEY_SERVICE_API.md)** - API key management, scopes, and authentication

## Quick Reference

- **[API Categories Reference](./API_CATEGORIES.md)** - Complete list of all endpoints categorized by authentication type

## API Categories

APIs are categorized by authentication and tenant requirements to make testing easier:

### 🔐 Multi-Tenant APIs
**Requires**: `X-Activation-Key` and `X-Site-URL` headers
- These APIs use tenant resolution middleware to identify the tenant
- Headers are validated and resolved to a `ConfigurationId` automatically
- **Services**: ContentService (most endpoints)

### 🌐 Open APIs
**Requires**: No authentication
- Publicly accessible endpoints
- **Services**: 
  - AuthService (login, register, tenant resolution)
  - ContentService (static data, some endpoints)
  - DocumentService (some maintenance endpoints)

### 🔑 JWT Auth APIs
**Requires**: `Authorization: Bearer <jwt-token>` header
- Requires valid JWT token from AuthService
- Token is validated against AuthService
- **Services**: 
  - DocumentService (most endpoints)
  - ApiKeyService (management endpoints)
  - AuthService (user management endpoints)

### 🔐 API Key APIs
**Requires**: `X-API-Key: <api-key>` or `Authorization: ApiKey <api-key>` header
- Alternative authentication method
- **Services**: ApiKeyService (validation endpoints)

## Base URLs

### Local Development
- **ContentService**: `http://localhost:5001` (HTTPS: `https://localhost:7001`)
- **AuthService**: `http://localhost:5058` (HTTPS: `https://localhost:7259`)
- **DocumentService**: `http://localhost:5002` (HTTPS: `https://localhost:7002`)
- **ApiKeyService**: `http://localhost:5003` (HTTPS: `https://localhost:7003`)

### Swagger UI
- **ContentService**: `http://localhost:5001/swagger`
- **AuthService**: `http://localhost:5058/swagger`
- **DocumentService**: `http://localhost:5002/swagger`
- **ApiKeyService**: `http://localhost:5003/swagger`

## Authentication Headers

### Multi-Tenant APIs
```http
X-Activation-Key: <your-activation-key>
X-Site-URL: <your-site-url>
Content-Type: application/json
```

### JWT Auth APIs
```http
Authorization: Bearer <jwt-token>
Content-Type: application/json
```

### API Key APIs
```http
X-API-Key: <api-key>
Content-Type: application/json
```
OR
```http
Authorization: ApiKey <api-key>
Content-Type: application/json
```

### Open APIs
```http
Content-Type: application/json
```

## Response Format

All services use a standard response format:

```json
{
  "success": true,
  "data": { ... },
  "message": "Operation successful",
  "errors": []
}
```

Error responses:

```json
{
  "success": false,
  "data": null,
  "message": "Error description",
  "errors": [
    {
      "field": "fieldName",
      "code": "ErrorCode",
      "message": "Error message"
    }
  ]
}
```

## Testing with Postman

1. **Set up environment variables**:
   ```json
   {
     "baseUrl_content": "http://localhost:5001",
     "baseUrl_auth": "http://localhost:5058",
     "baseUrl_document": "http://localhost:5002",
     "baseUrl_apikey": "http://localhost:5003",
     "activationKey": "<your-activation-key>",
     "siteUrl": "<your-site-url>",
     "jwtToken": "<jwt-token-from-login>",
     "apiKey": "<api-key>"
   }
   ```

2. **For Multi-Tenant APIs** (ContentService):
   - Add `X-Activation-Key` and `X-Site-URL` headers to every request
   - See [API Categories Reference](./API_CATEGORIES.md) for complete list

3. **For JWT Auth APIs**:
   - First, call AuthService `/api/v1/auth/login` to get a JWT token
   - Add `Authorization: Bearer <token>` header to requests
   - See [API Categories Reference](./API_CATEGORIES.md) for complete list

4. **For API Key APIs**:
   - Create an API key using ApiKeyService (requires JWT token)
   - Add `X-API-Key: <api-key>` header to requests
   - See [API Categories Reference](./API_CATEGORIES.md) for complete list

5. **For Open APIs**:
   - No authentication needed
   - Just send requests with `Content-Type: application/json`
   - See [API Categories Reference](./API_CATEGORIES.md) for complete list

## Health Checks

All services expose a `/health` endpoint:

```http
GET http://localhost:5001/health
GET http://localhost:5003/health
```

