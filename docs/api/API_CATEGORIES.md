# API Categories Reference

Quick reference guide for categorizing APIs by authentication and tenant requirements.

## Category Icons

- 🔐 **Multi-Tenant APIs** - Require `X-Activation-Key` and `X-Site-URL` headers
- 🌐 **Open APIs** - No authentication required
- 🔑 **JWT Auth APIs** - Require `Authorization: Bearer <jwt-token>` header
- 🔐 **API Key APIs** - Require `X-API-Key` or `Authorization: ApiKey <api-key>` header

---

## ContentService

### 🔐 Multi-Tenant APIs
**Headers Required**:
```http
X-Activation-Key: <your-activation-key>
X-Site-URL: <your-site-url>
Content-Type: application/json
```

**Endpoints**:
- `POST /api/v1/insight-listing` - Get insight listing
- `POST /api/v1/insight-categories` - Get insight categories
- `POST /api/v1/insight-page` - Get insight page
- `POST /api/v1/insight-doc-tracking` - Track document download
- `POST /api/v1/related_insights` - Get related insights
- `POST /api/v1/featured-insights` - Get featured insights
- `POST /api/v1/nonhosted-insights` - Get non-hosted insight redirect
- `POST /api/v1/insights-page-view` - Track page view
- `POST /api/v1/insight-page-access` - Check page access
- `POST /api/v1/preview-insights` - Get preview insight
- `POST /api/v1/insights-sharing-email` - Share insight via email
- `GET /api/v1/configuration` - Get configuration
- `POST /api/v1/contact-form` - Submit contact form
- `POST /api/v1/newsletter` - Subscribe to newsletter

### 🌐 Open APIs
**Headers Required**:
```http
Content-Type: application/json
```

**Endpoints**:
- `GET /api/v1/common/static-data` - Get static data
- `POST /api/v1/common/region-criteria` - Get region criteria

---

## AuthService

### 🌐 Open APIs
**Headers Required**:
```http
Content-Type: application/json
```

**Endpoints**:
- `POST /api/v1/auth/register` - Register user
- `POST /api/v1/auth/login` - Login
- `POST /api/v1/auth/refresh` - Refresh token
- `POST /api/v1/auth/validate` - Validate token
- `POST /api/v1/auth/forgot-password` - Forgot password
- `POST /api/v1/auth/reset-password` - Reset password
- `POST /api/v1/auth/verify-otp` - Verify OTP
- `POST /api/v1/auth/resend-otp` - Resend OTP
- `POST /api/v1/configuration/resolve` - Resolve tenant (requires `activation_key` and `site_url` in body)

### 🔑 JWT Auth APIs
**Headers Required**:
```http
Authorization: Bearer <jwt-token>
Content-Type: application/json
```

**Endpoints**:
- `GET /api/v1/auth/user` - Get current user
- `PUT /api/v1/auth/user` - Update user
- `POST /api/v1/auth/logout` - Logout

---

## DocumentService

### 🔑 JWT Auth APIs
**Headers Required**:
```http
Authorization: Bearer <jwt-token>
Content-Type: application/json
```

**Endpoints**:
- `POST /api/v1/agreements/sign` - Sign agreement
- `GET /api/v1/agreements/{propertyId}` - Get agreement
- `GET /api/v1/agreements/access-requests` - Get access requests
- `POST /api/v1/agreements/generate-zip` - Generate zip
- `GET /api/v1/document-vault/structure` - Get vault structure
- `GET /api/v1/document-vault/user-access` - Check user access
- `GET /api/v1/document-vault/downloads` - Get downloads
- `POST /api/v1/document-vault/validate-blobs` - Validate blobs
- `POST /api/v1/pdf-extraction/extract` - Extract property data

### 🌐 Open APIs
**Headers Required**:
```http
Content-Type: application/json
```

**Endpoints**:
- `POST /api/v1/maintenance/cleanup-temp-files` - Cleanup temp files

---

## ApiKeyService

### 🔑 JWT Auth APIs
**Headers Required**:
```http
Authorization: Bearer <jwt-token>
Content-Type: application/json
```

**Endpoints**:
- `POST /api/v1/apikeys` - Create API key
- `GET /api/v1/apikeys` - Get all API keys
- `GET /api/v1/apikeys/{id}` - Get API key by ID
- `PUT /api/v1/apikeys/{id}` - Update API key
- `DELETE /api/v1/apikeys/{id}` - Delete API key
- `GET /api/v1/apikeys/scopes` - Get API key scopes

### 🔐 API Key APIs
**Headers Required**:
```http
X-API-Key: <api-key>
Content-Type: application/json
```
OR
```http
Authorization: ApiKey <api-key>
Content-Type: application/json
```

**Endpoints**:
- `POST /api/v1/apikeys/validate` - Validate API key
- `POST /api/v1/apikeys/validate-request` - Validate API key request

---

## Testing Tips

### For Multi-Tenant APIs:
1. Get your activation key and site URL from your tenant configuration
2. Add both headers to every request
3. The middleware will automatically resolve ConfigurationId

### For JWT Auth APIs:
1. First, call AuthService `/api/v1/auth/login` to get a JWT token
2. Use the token in `Authorization: Bearer <token>` header
3. Tokens expire - use refresh token endpoint when needed

### For API Key APIs:
1. Create an API key using ApiKeyService (requires JWT token)
2. Use the API key in `X-API-Key` header or `Authorization: ApiKey <key>` header

### For Open APIs:
1. No authentication needed
2. Just send the request with `Content-Type: application/json`

---

## Postman Environment Variables

Recommended environment variables for testing:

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

