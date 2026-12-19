# ContentService API Documentation

Complete API documentation for ContentService, including insights, static data, configuration, contact forms, and newsletters.

## Base Information

- **Base URL**: `http://localhost:5001` (HTTPS: `https://localhost:7001`)
- **Swagger UI**: `http://localhost:5001/swagger`
- **API Version**: `v1`
- **API Category**: 🔐 **Multi-Tenant APIs** (most endpoints) + 🌐 **Open APIs** (static data)

## API Categories

### 🔐 Multi-Tenant APIs
**Requires**: `X-Activation-Key` and `X-Site-URL` headers

These endpoints use tenant resolution middleware to automatically resolve the tenant from the headers. The middleware validates the headers and resolves them to a `ConfigurationId` internally.


**Endpoints**:
- All Insights API endpoints (`/api/v1/insight-*`)
- Configuration API (`/api/v1/configuration`)
- Contact Form API (`/api/v1/contact-form`)
- Newsletter API (`/api/v1/newsletter`)

### 🌐 Open APIs
**Requires**: No authentication

These endpoints are publicly accessible and don't require tenant resolution.


**Endpoints**:
- Static Data API (`/api/v1/common/static-data`)
- Region Criteria API (`/api/v1/common/region-criteria`)

## Important Notes

1. **Tenant Resolution**: Multi-tenant endpoints automatically resolve `ConfigurationId` from `X-Activation-Key` and `X-Site-URL` headers. You don't need to send `ConfigurationId` header manually.

2. **JWT Token**: Optional for most endpoints. If provided, user-specific data (like user ID from claims) will be used.

3. **Missing Headers**: If `X-Activation-Key` or `X-Site-URL` are missing, the endpoint will work but may return empty results (ConfigurationId = 0).

---

## 1. Insights API

### 1.1 Get Insight Listing

Get paginated list of insights.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/insight-listing
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json

{
  "category": "Market Reports",
  "page": 1,
  "pageSize": 9
}
```

---

### 1.2 Get Insight Categories

Get all available insight categories.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/insight-categories
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json

{}
```

---

### 1.3 Get Insight Page

Get detailed information for a single insight page.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/insight-page
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "insightId": "123",
  "isInsightView": false,
  "device": "desktop"
}
```

---

### 1.4 Track Insight Document Download

Track when a user downloads an insight document.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/insight-doc-tracking
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "insightId": 123
}
```

---

### 1.5 Get Related Insights

Get insights related to a specific insight.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/related_insights
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json

{
  "category": "Market Reports",
  "insightId": 123
}
```

---

### 1.6 Get Featured Insights

Get featured insights for the homepage.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/featured-insights
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json

{}
```

---

### 1.7 Get Non-Hosted Insight Redirect

Get redirect URL for non-hosted insights.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/nonhosted-insights
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "hashId": "abc123"
}
```

---

### 1.8 Check Insight Page Token

Validate an insight page access token.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/check-insights-page
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "token": "abc123xyz"
}
```

---

### 1.9 Track Insights Page View

Track when a user views an insight page.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/insights-page-view
Content-Type: application/json

{
  "insightId": 123,
  "configurationsId": 1,
  "hostedConfigurationId": 1,
  "nonhost": false
}
```

---

### 1.10 Check Insight Page Access

Check if a user has access to an insight page.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/insight-page-access
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "isRequest": false
}
```

---

### 1.11 Get Preview Insight

Get preview data for an insight (for preview/editing).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/preview-insights
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json

{
  "hashId": "abc123"
}
```

---

### 1.12 Share Insight via Email

Share an insight with someone via email.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/insights-sharing-email
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
Content-Type: application/json

{
  "propertyId": 123,
  "shareEmail": "recipient@example.com",
  "yourEmail": "sender@example.com",
  "yourName": "John Doe",
  "subject": "Check out this insight",
  "message": "I thought you might find this interesting...",
  "insightsData": {
    "url": "https://example.com/insight/123"
  }
}
```

---

## 2. Common/Static Data API

### 2.1 Get Static Data

Get all static/lookup data (exchange statuses, industry roles, etc.).

**Postman Example**:
```
GET {{baseUrl}}/api/v1/common/static-data
```

---

### 2.2 Get Region Criteria

Get acquisition criteria types (states) and subtypes (cities) filtered by region.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/common/region-criteria
Content-Type: application/json

{
  "regionIds": [1, 2, 3]
}
```

---

## 3. Configuration API

### 3.1 Get Configuration

Get site configuration for the current tenant.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/get-configuration
X-Activation-Key: {{activationKey}}
X-Site-URL: {{siteUrl}}
```

---

## 4. Contact Form API

### 4.1 Submit Contact Form

Submit a contact form submission.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/contact-form/submit
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phone": "+1-555-123-4567",
  "subject": "General Inquiry",
  "message": "I would like to know more about your services.",
  "configurationId": 1
}
```

---

## 5. Newsletter API

### 5.1 Subscribe to Newsletter

Subscribe an email address to the newsletter.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/newsletter/subscribe
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "email": "subscriber@example.com"
}
```

---

## Error Responses

All endpoints may return the following error responses:

### 400 Bad Request
```json
{
  "success": false,
  "data": null,
  "message": "Validation failed",
  "errors": [
    {
      "field": "email",
      "code": "Required",
      "message": "Email is required"
    }
  ]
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

### 500 Internal Server Error
```json
{
  "success": false,
  "data": null,
  "message": "An error occurred while processing your request",
  "errors": []
}
```

---

## Postman Collection Setup

### Environment Variables

Create a Postman environment with:

```
baseUrl: http://localhost:5001
activationKey: <your-activation-key>
siteUrl: <your-site-url>
jwtToken: <your-jwt-token>
```

### Pre-request Script (Optional)

```javascript
// Auto-set tenant headers if not already set
if (!pm.request.headers.has("X-Activation-Key")) {
    pm.request.headers.add({
        key: "X-Activation-Key",
        value: pm.environment.get("activationKey")
    });
}
if (!pm.request.headers.has("X-Site-URL")) {
    pm.request.headers.add({
        key: "X-Site-URL",
        value: pm.environment.get("siteUrl")
    });
}
```

---

## Testing Checklist

- [ ] Health check: `GET /health`
- [ ] Get static data: `GET /api/v1/common/static-data`
- [ ] Get insight listing: `POST /api/v1/insight-listing`
- [ ] Get insight page: `POST /api/v1/insight-page`
- [ ] Submit contact form: `POST /api/v1/contact-form/submit`
- [ ] Subscribe to newsletter: `POST /api/v1/newsletter/subscribe`
- [ ] Get configuration: `GET /api/v1/get-configuration`
