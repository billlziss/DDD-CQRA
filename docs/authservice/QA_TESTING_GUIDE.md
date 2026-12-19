# ApiKeyService Microservice - QA Testing Guide

## Table of Contents
1. [Overview](#overview)
2. [Test Environment Setup](#test-environment-setup)
3. [Test Scenarios](#test-scenarios)
4. [API Endpoints Testing](#api-endpoints-testing)
5. [Security Testing](#security-testing)
6. [Performance Testing](#performance-testing)
7. [Integration Testing](#integration-testing)
8. [Test Data Requirements](#test-data-requirements)
9. [Known Issues & Limitations](#known-issues--limitations)

---

## Overview

**Service Name:** ApiKeyService  
**Base URL (Dev):** `https://appsvc-micsvc-apikey-dev.azurewebsites.net`  
**Base URL (Local):** `https://localhost:5002`  
**API Version:** v1  
**Technology Stack:** .NET 8.0, ASP.NET Core, Entity Framework Core, Argon2id Hashing

### Key Features
- API Key Generation & Management
- API Key Validation
- Scope-Based Authorization
- Endpoint-to-Scope Mapping
- Dynamic Scope Authorization
- Request Validation

---

## Test Environment Setup

### Prerequisites
1. **Postman** or **REST Client**
2. **Database Access** (for data verification)
3. **Azure App Service** access
4. **Valid API Keys** (generated via service)

### Environment Variables
```json
{
  "baseUrl": "https://appsvc-micsvc-apikey-dev.azurewebsites.net",
  "testApiKey": "dk_...",
  "testUserId": 1,
  "testScope": "apikeys:read"
}
```

### Configuration
- **API Key Settings:**
  - Prefix: `dk_`
  - Length: 43 characters
  - Header Name: `X-API-Key`
  - Hashing: Argon2id
  - Cache Expiration: 5 minutes

---

## Test Scenarios

### 1. API Key Creation

#### Test Case 1.1: Create API Key (JWT Authenticated)
**Endpoint:** `POST /api/v1/apikeys`  
**Headers:**
```
Authorization: Bearer {jwt_token}
Content-Type: application/json
```
**Request:**
```json
{
  "label": "QA Test Key",
  "scopes": ["apikeys:read", "apikeys:write"],
  "expiresAt": "2025-12-31T23:59:59Z"
}
```

**Expected Result:**
- Status: `201 Created`
- Response contains:
  - `apiKeyId`
  - `apiKey` (full key with prefix - only shown once)
  - `label`
  - `scopes`
  - `expiresAt`
  - `createdAt`
- API key stored in database (hashed)
- Original key not stored (only hash)

**Validation:**
- Verify key starts with `dk_`
- Verify key length is 43 characters
- Verify key hash stored in database
- Verify scopes assigned correctly

#### Test Case 1.2: Create API Key with Invalid Scopes
**Request:**
```json
{
  "label": "Test Key",
  "scopes": ["invalid:scope"]
}
```
**Expected Result:**
- Status: `400 Bad Request`
- Validation error for invalid scope

#### Test Case 1.3: Create API Key Without Authentication
**Request:** No Authorization header  
**Expected Result:**
- Status: `401 Unauthorized`

---

### 2. API Key Validation

#### Test Case 2.1: Validate Valid API Key
**Endpoint:** `POST /api/v1/apikeys/validate`  
**Headers:**
```
X-API-Key: dk_valid_api_key_here
```

**Expected Result:**
- Status: `200 OK`
- Response:
```json
{
  "status": "success",
  "data": {
    "isValid": true,
    "userId": 1,
    "apiKeyId": 123,
    "scopes": ["apikeys:read"]
  }
}
```

#### Test Case 2.2: Validate Invalid API Key
**Headers:**
```
X-API-Key: dk_invalid_key
```
**Expected Result:**
- Status: `200 OK` (validation endpoint returns 200)
- Response:
```json
{
  "status": "error",
  "data": {
    "isValid": false,
    "errorMessage": "Invalid or expired API key"
  }
}
```

#### Test Case 2.3: Validate Expired API Key
**Prerequisites:** Use expired API key  
**Expected Result:**
- Status: `200 OK`
- Response: `{ "isValid": false, "errorMessage": "API key has expired" }`

#### Test Case 2.4: Validate Revoked API Key
**Prerequisites:** Use revoked API key  
**Expected Result:**
- Status: `200 OK`
- Response: `{ "isValid": false, "errorMessage": "API key has been revoked" }`

#### Test Case 2.5: Validate Without API Key Header
**Request:** No `X-API-Key` header  
**Expected Result:**
- Status: `400 Bad Request`
- Error: "API key is required"

---

### 3. Request Validation

#### Test Case 3.1: Validate Request with Valid API Key and Scopes
**Endpoint:** `POST /api/v1/apikeys/validate-request`  
**Headers:**
```
X-API-Key: dk_valid_api_key
Content-Type: application/json
```
**Request:**
```json
{
  "apiKey": "dk_valid_api_key",
  "httpMethod": "GET",
  "route": "/api/v1/apikeys"
}
```

**Prerequisites:** 
- API key has `apikeys:read` scope
- Endpoint mapping exists: `GET /api/v1/apikeys` → `apikeys:read`

**Expected Result:**
- Status: `200 OK`
- Response:
```json
{
  "status": "success",
  "data": {
    "isValid": true,
    "hasAccess": true,
    "userId": 1,
    "keyScopes": ["apikeys:read"],
    "requiredScopes": ["apikeys:read"]
  }
}
```

#### Test Case 3.2: Validate Request with Insufficient Scopes
**Request:**
```json
{
  "apiKey": "dk_key_with_read_only",
  "httpMethod": "POST",
  "route": "/api/v1/apikeys"
}
```

**Prerequisites:**
- API key only has `apikeys:read` scope
- Endpoint requires `apikeys:write` scope

**Expected Result:**
- Status: `403 Forbidden`
- Response:
```json
{
  "status": "error",
  "errors": [
    {
      "field": "scopes",
      "code": "InsufficientScopes",
      "message": "Insufficient scopes for this endpoint"
    }
  ]
}
```

#### Test Case 3.3: Validate Request with Unmapped Endpoint
**Request:**
```json
{
  "apiKey": "dk_valid_key",
  "httpMethod": "GET",
  "route": "/api/v1/unknown-endpoint"
}
```

**Prerequisites:** No endpoint mapping exists for this route

**Expected Result:**
- Status: `200 OK` (validation succeeds)
- Response:
```json
{
  "status": "success",
  "data": {
    "isValid": true,
    "hasAccess": false,
    "errorMessage": "No scope mapping configured for this endpoint"
  }
}
```

**Note:** This implements "fail-closed" security - unmapped endpoints are denied by default.

#### Test Case 3.4: Validate Request – Payload Constraints (Route length, request size)

**Payload constraints (see ARCHITECTURE.md):**
- Request body: max **64 KB**
- `route`: max **2,048** characters
- `httpMethod`: one of GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS, TRACE

**3.4a – Route too long**  
Send a body with `route` longer than 2,048 characters.

**Expected Result:**
- Status: `400 Bad Request`
- Validation error indicating route must not exceed 2048 characters

**3.4b – Invalid HTTP method**  
Send a body with e.g. `"httpMethod": "INVALID"`.

**Expected Result:**
- Status: `400 Bad Request`
- Validation error indicating allowed HTTP methods

**3.4c – Request body too large**  
Send a body larger than 64 KB (e.g. a very long string in one of the fields).

**Expected Result:**
- Status: `413 Payload Too Large`
- Error message indicating request body exceeds maximum allowed size

**3.4d – Missing required fields**  
Send a body missing `apiKey`, `httpMethod`, or `route`, or with empty strings.

**Expected Result:**
- Status: `400 Bad Request`
- Validation errors for required fields

---

### 4. API Key Management

#### Test Case 4.1: List API Keys
**Endpoint:** `GET /api/v1/apikeys`  
**Headers:**
```
Authorization: Bearer {jwt_token}
```

**Expected Result:**
- Status: `200 OK`
- Response contains array of API keys (without actual key values)
- Only shows keys for authenticated user

#### Test Case 4.2: Get API Key by ID
**Endpoint:** `GET /api/v1/apikeys/{id}`  
**Headers:**
```
Authorization: Bearer {jwt_token}
```

**Expected Result:**
- Status: `200 OK`
- Response contains API key metadata (no actual key)

#### Test Case 4.3: Revoke API Key
**Endpoint:** `POST /api/v1/apikeys/{id}/revoke`  
**Headers:**
```
Authorization: Bearer {jwt_token}
```

**Expected Result:**
- Status: `200 OK`
- API key marked as revoked
- Revoked key cannot be used for validation

#### Test Case 4.4: Rotate API Key
**Endpoint:** `POST /api/v1/apikeys/{id}/rotate`  
**Headers:**
```
Authorization: Bearer {jwt_token}
```
**Request:**
```json
{
  "label": "Rotated Key"
}
```

**Expected Result:**
- Status: `200 OK`
- New API key returned (old key revoked)
- New key has same scopes as old key

---

### 5. Scope Management

#### Test Case 5.1: List Scope Definitions
**Endpoint:** `GET /api/v1/scopes`  
**Headers:**
```
Authorization: Bearer {jwt_token}
```

**Expected Result:**
- Status: `200 OK`
- Response contains all available scope definitions

#### Test Case 5.2: Create Scope Definition
**Endpoint:** `POST /api/v1/scopes`  
**Headers:**
```
Authorization: Bearer {jwt_token}
```
**Request:**
```json
{
  "name": "users:admin",
  "description": "Admin access to users",
  "resourceId": 1,
  "actionId": 2
}
```

**Expected Result:**
- Status: `201 Created`
- Scope definition created

---

### 6. Endpoint Mapping Management

#### Test Case 6.1: Create Endpoint Mapping
**Endpoint:** `POST /api/v1/endpoint-mappings`  
**Headers:**
```
Authorization: Bearer {jwt_token}
```
**Request:**
```json
{
  "httpMethod": "GET",
  "route": "/api/v1/users",
  "requiredScopes": ["users:read"],
  "isActive": true
}
```

**Expected Result:**
- Status: `201 Created`
- Endpoint mapping created
- Requests to this endpoint now require specified scopes

#### Test Case 6.2: List Endpoint Mappings
**Endpoint:** `GET /api/v1/endpoint-mappings`  
**Expected Result:**
- Status: `200 OK`
- Response contains all endpoint mappings

---

## Security Testing

### 1. API Key Security
- ✅ Test API key hashing (Argon2id)
- ✅ Test API key prefix validation
- ✅ Test API key length validation
- ✅ Test revoked key rejection
- ✅ Test expired key rejection

### 2. Authorization Security
- ✅ Test scope-based access control
- ✅ Test fail-closed behavior (unmapped endpoints denied)
- ✅ Test insufficient scope rejection
- ✅ Test JWT authentication for management endpoints

### 3. Input Validation
- ✅ Test SQL injection attempts
- ✅ Test XSS attempts
- ✅ Test malformed JSON
- ✅ Test invalid scope names

### 4. Rate Limiting
- ⚠️ **Note:** Rate limiting not currently implemented
- **Recommendation:** Test with high request volume

---

## Performance Testing

### Load Testing Scenarios

#### Scenario 1: API Key Validation
- **Target:** 1000 requests/second
- **Duration:** 5 minutes
- **Expected:** < 50ms average response time (with caching)
- **Success Rate:** > 99.9%

#### Scenario 2: Request Validation
- **Target:** 500 requests/second
- **Duration:** 5 minutes
- **Expected:** < 100ms average response time
- **Success Rate:** > 99%

#### Scenario 3: Concurrent API Key Creation
- **Users:** 100 concurrent users
- **Action:** Create API keys simultaneously
- **Expected:** All requests complete within 5 seconds

### Cache Performance
- **Test:** Validate same API key 1000 times
- **Expected:** First request hits database, subsequent requests use cache
- **Cache TTL:** 5 minutes

---

## Integration Testing

### 1. AuthService Integration
- Test ApiKeyService validates JWT tokens via AuthService
- Test AuthService `/api/v1/auth/validate` endpoint
- Test JWT token expiration handling

### 2. Database Integration
- Test database connection resilience
- Test transaction rollback on errors
- Test connection pooling
- Test migration execution

### 3. Scope System Integration
- Test scope definitions seeding
- Test endpoint mapping resolution
- Test dynamic scope authorization

---

## Test Data Requirements

### Required Test API Keys
1. **Valid Active Key**
   - Prefix: `dk_`
   - Scopes: `["apikeys:read", "apikeys:write"]`
   - Expires: Future date
   - Status: Active

2. **Expired Key**
   - Expires: Past date
   - Status: Active (but expired)

3. **Revoked Key**
   - Status: Revoked
   - Expires: Future date

4. **Read-Only Key**
   - Scopes: `["apikeys:read"]`
   - Status: Active

### Required Test Scopes
1. **apikeys:read** - Read API keys
2. **apikeys:write** - Create/update API keys
3. **apikeys:delete** - Delete API keys
4. **users:read** - Read users
5. **users:write** - Create/update users

### Required Endpoint Mappings
1. `GET /api/v1/apikeys` → `["apikeys:read"]`
2. `POST /api/v1/apikeys` → `["apikeys:write"]`
3. `DELETE /api/v1/apikeys/{id}` → `["apikeys:delete"]`
4. `GET /api/v1/users` → `["users:read"]`
5. `POST /api/v1/users` → `["users:write"]`

---

## Known Issues & Limitations

### Current Limitations
1. **Rate Limiting:** Not implemented
2. **Key Rotation:** Old key immediately invalid (no grace period)
3. **Scope Validation:** Exact string matching (no wildcards)
4. **Cache Distribution:** In-memory only (not distributed)

### Known Issues
1. **Fail-Closed Security:** Unmapped endpoints denied (by design)
2. **API Key Display:** Full key only shown once on creation

---

## Test Execution Checklist

### Pre-Deployment Testing
- [ ] All test cases pass
- [ ] Security tests pass
- [ ] Performance benchmarks met
- [ ] Integration tests pass
- [ ] Database migrations tested
- [ ] Scope seeding verified
- [ ] Endpoint mappings configured

### Post-Deployment Testing
- [ ] Health check endpoint responds
- [ ] API key validation working
- [ ] Request validation working
- [ ] Database connectivity verified
- [ ] AuthService integration verified
- [ ] Logging working correctly
- [ ] Cache functioning properly

---

## Reporting Issues

When reporting issues, include:
1. **Endpoint:** Full URL and HTTP method
2. **Request:** Headers and body
3. **Response:** Status code and body
4. **Environment:** Dev/QA/Prod
5. **Timestamp:** When issue occurred
6. **Steps to Reproduce:** Detailed steps
7. **Expected vs Actual:** Clear comparison
8. **API Key:** (Masked - first 8 chars only)

---

## Contact

For questions or issues:
- **Team:** ApiKeyService Development Team
- **Repository:** `Microservices/ApiKeyService`
- **Documentation:** See `README.md` in repository root

