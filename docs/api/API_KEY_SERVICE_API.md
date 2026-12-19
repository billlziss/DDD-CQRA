# ApiKeyService API Documentation

Complete API documentation for ApiKeyService, including API key management, scopes, and authentication validation.

## Base Information

- **Base URL**: `http://localhost:5003` (HTTPS: `https://localhost:7003`)
- **Swagger UI**: `http://localhost:5003/swagger`
- **API Version**: `v1`
- **API Categories**: 🔑 **JWT Auth APIs** (management) + 🔐 **API Key APIs** (validation)

## API Categories

### 🔑 JWT Auth APIs
**Requires**: `Authorization: Bearer <jwt-token>` header

These endpoints require a valid JWT token for managing API keys.


**Endpoints**:
- Create API Key (`POST /api/v1/apikeys`)
- Get All API Keys (`GET /api/v1/apikeys`)
- Get API Key by ID (`GET /api/v1/apikeys/{id}`)
- Update API Key (`PUT /api/v1/apikeys/{id}`)
- Delete API Key (`DELETE /api/v1/apikeys/{id}`)
- Get API Key Scopes (`GET /api/v1/apikeys/scopes`)

### 🔐 API Key APIs
**Requires**: `X-API-Key: <api-key>` or `Authorization: ApiKey <api-key>` header

These endpoints use API key authentication for validation.


**Endpoints**:
- Validate API Key (`POST /api/v1/apikeys/validate`)
- Validate API Key Request (`POST /api/v1/apikeys/validate-request`)

## Authentication

### JWT Bearer Token
For management endpoints:
```http
Authorization: Bearer <jwt-token>
```

### API Key
For validation endpoints:
```http
X-API-Key: <api-key>
```
or
```http
Authorization: ApiKey <api-key>
```

---

## 1. API Keys Management

### 1.1 Create API Key

Create a new API key for the current user.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/apikeys
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "label": "My API Key",
  "scopes": ["read:properties", "write:properties"],
  "expiresAt": "2025-12-31T23:59:59Z"
}
```

---

### 1.2 Get All API Keys

Get all API keys for the current user.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/apikeys
Authorization: Bearer {{jwtToken}}
```

---

### 1.3 Get API Key by ID

Get detailed information for a specific API key.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/apikeys/1
Authorization: Bearer {{jwtToken}}
```

---

### 1.4 Revoke API Key

Revoke an API key (makes it unusable but doesn't delete it).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/apikeys/1/revoke
Authorization: Bearer {{jwtToken}}
```

---

### 1.5 Rotate API Key

Rotate (regenerate) an API key. Returns a new key (shown only once).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/apikeys/1/rotate
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "immediateRevoke": false
}
```

---

### 1.6 Delete API Key

Permanently delete an API key.

**Postman Example**:
```
DELETE {{baseUrl}}/api/v1/apikeys/1
Authorization: Bearer {{jwtToken}}
```

---

### 1.7 Validate API Key

Validate an API key and get its information. **Public endpoint** (no authentication required).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/apikeys/validate
Content-Type: application/json
X-API-Key: {{apiKey}}
```

---

### 1.8 Validate Request

Validate an API key request (API key + HTTP method + route) and check scope access. **Public endpoint** (no authentication required). Used by other microservices.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/apikeys/validate-request
Content-Type: application/json

{
  "apiKey": "{{apiKey}}",
  "httpMethod": "GET",
  "route": "/api/v1/properties"
}
```

---

## 2. Scopes Management (Admin Only)

### 2.1 Create Scope Definition

Create a new scope definition (combines action + resource).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/scopes
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "actionId": 1,
  "resourceId": 2,
  "description": "Read properties"
}
```

---

### 2.2 Get All Scopes

Get all scope definitions.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/scopes
Authorization: Bearer {{jwtToken}}
```

---

## 3. Scope Actions Management (Admin Only)

### 3.1 Create Scope Action

Create a new scope action (e.g., "read", "write", "delete").

**Postman Example**:
```
POST {{baseUrl}}/api/v1/scope-actions
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "code": "read",
  "name": "Read",
  "description": "Read operation",
  "displayOrder": 1
}
```

---

### 3.2 Get All Scope Actions

Get all scope actions.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/scope-actions?activeOnly=true
Authorization: Bearer {{jwtToken}}
```

---

### 3.3 Get Scope Action by ID

Get a specific scope action.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/scope-actions/1
Authorization: Bearer {{jwtToken}}
```

---

### 3.4 Update Scope Action

Update a scope action.

**Postman Example**:
```
PUT {{baseUrl}}/api/v1/scope-actions/1
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "name": "Read Operation",
  "description": "Updated description",
  "displayOrder": 1
}
```

---

## 4. Scope Resources Management (Admin Only)

### 4.1 Create Scope Resource

Create a new scope resource (e.g., "properties", "insights", "users").

**Postman Example**:
```
POST {{baseUrl}}/api/v1/scope-resources
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "code": "properties",
  "name": "Properties",
  "description": "Property resources",
  "displayOrder": 1
}
```

---

### 4.2 Get All Scope Resources

Get all scope resources.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/scope-resources?activeOnly=true
Authorization: Bearer {{jwtToken}}
```

---

### 4.3 Get Scope Resource by ID

Get a specific scope resource.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/scope-resources/1
Authorization: Bearer {{jwtToken}}
```

---

### 4.4 Update Scope Resource

Update a scope resource.

**Postman Example**:
```
PUT {{baseUrl}}/api/v1/scope-resources/1
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "name": "Property Resources",
  "description": "Updated description",
  "displayOrder": 1
}
```

---

## 5. Endpoint Mappings Management (Admin Only)

### 5.1 Create Endpoint Mapping

Map an HTTP method + route to required scopes.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/endpoint-mappings
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "httpMethod": "GET",
  "route": "/api/v1/properties",
  "requiredScopes": ["read:properties"]
}
```

---

### 5.2 Get All Endpoint Mappings

Get all endpoint mappings.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/endpoint-mappings
Authorization: Bearer {{jwtToken}}
```

---

### 5.3 Update Endpoint Mapping

Update the required scopes for an endpoint mapping.

**Postman Example**:
```
PUT {{baseUrl}}/api/v1/endpoint-mappings/1
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "requiredScopes": ["read:properties", "write:properties"]
}
```

---

### 5.4 Delete Endpoint Mapping

Delete an endpoint mapping.

**Postman Example**:
```
DELETE {{baseUrl}}/api/v1/endpoint-mappings/1
Authorization: Bearer {{jwtToken}}
```

---

## Error Responses

### 400 Bad Request
```json
{
  "success": false,
  "data": null,
  "message": "Validation failed",
  "errors": [
    {
      "field": "label",
      "code": "Required",
      "message": "Label is required"
    }
  ]
}
```

### 401 Unauthorized
```json
{
  "success": false,
  "data": null,
  "message": "Unauthorized",
  "errors": []
}
```

### 403 Forbidden
```json
{
  "success": false,
  "data": null,
  "message": "You do not have permission to access this resource",
  "errors": []
}
```

### 404 Not Found
```json
{
  "success": false,
  "data": null,
  "message": "Resource not found",
  "errors": []
}
```

### 409 Conflict
```json
{
  "success": false,
  "data": null,
  "message": "Resource already exists",
  "errors": []
}
```

---

## Postman Collection Setup

### Environment Variables

Create a Postman environment with:

```
baseUrl: http://localhost:5003
jwtToken: <your-jwt-token>
apiKey: <your-api-key>
```

### Pre-request Script (Optional)

```javascript
// Auto-set Authorization header if not already set
if (!pm.request.headers.has("Authorization")) {
    const token = pm.environment.get("jwtToken");
    if (token) {
        pm.request.headers.add({
            key: "Authorization",
            value: `Bearer ${token}`
        });
    }
}
```

---

## Testing Checklist

### API Key Management
- [ ] Create API key: `POST /api/v1/apikeys`
- [ ] Get all API keys: `GET /api/v1/apikeys`
- [ ] Get API key by ID: `GET /api/v1/apikeys/{id}`
- [ ] Validate API key: `POST /api/v1/apikeys/validate`
- [ ] Validate request: `POST /api/v1/apikeys/validate-request`
- [ ] Rotate API key: `POST /api/v1/apikeys/{id}/rotate`
- [ ] Revoke API key: `POST /api/v1/apikeys/{id}/revoke`
- [ ] Delete API key: `DELETE /api/v1/apikeys/{id}`

### Scope Management (Admin)
- [ ] Get all scopes: `GET /api/v1/scopes`
- [ ] Create scope: `POST /api/v1/scopes`
- [ ] Get all scope actions: `GET /api/v1/scope-actions`
- [ ] Create scope action: `POST /api/v1/scope-actions`
- [ ] Get all scope resources: `GET /api/v1/scope-resources`
- [ ] Create scope resource: `POST /api/v1/scope-resources`
- [ ] Get all endpoint mappings: `GET /api/v1/endpoint-mappings`
- [ ] Create endpoint mapping: `POST /api/v1/endpoint-mappings`

---

## Scope Examples

Common scope patterns:

- `read:properties` - Read properties
- `write:properties` - Create/update properties
- `delete:properties` - Delete properties
- `read:insights` - Read insights
- `write:insights` - Create/update insights
- `read:users` - Read users
- `write:users` - Create/update users
- `admin:*` - Admin access (wildcard)

Scope format: `<action>:<resource>`

