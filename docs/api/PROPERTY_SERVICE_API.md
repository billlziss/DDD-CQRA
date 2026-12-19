# PropertyService API Documentation

Complete API documentation for PropertyService, including property search, details, favorites, interactions, access/privacy checks, agents, and Azure Search indexing.

## Base Information

- **Base URL**: `http://localhost:5281` (HTTPS: `https://localhost:7283`)
- **Swagger UI**: `http://localhost:5281/swagger`
- **API Version**: `v1`
- **API Categories**: 🌐 **Open APIs** (most endpoints) + 🔑 **JWT Auth APIs** (admin + some user endpoints)

## API Categories

### 🌐 Open APIs
**Requires**: No authentication

These endpoints are public (decorated with `[AllowAnonymous]`) and can be called without a JWT token. Some of them still require a `ConfigurationId` query parameter or header.

### 🔑 JWT Auth APIs
**Requires**: `Authorization: Bearer <jwt-token>` header

These endpoints require a valid JWT token from AuthService. Token is validated via shared `AddDatumAuthentication` configuration.

### Tenant / Configuration

PropertyService is **not yet using** the shared `X-Activation-Key` + `X-Site-URL` tenant resolution middleware. Instead it uses:

- **Body / Query parameters**: `configurationId` (most child-site compatible endpoints)
- **Headers** (for some access/privacy checks and tour-sharing):
  - `X-Configuration-Id: <int>` (preferred)
  - `ConfigurationId: <int>` (legacy, still supported in a few places)

When testing in Postman, you will typically:

- Include `configurationId` in the **request body or query string**, and/or
- Include `X-Configuration-Id` header where documented below.

## 1. Property Search & Listing (Public)

Base route: `api/v1/properties`

### 1.1 Search Properties

Search/list properties with advanced filters.

**Postman Example**:

```http
POST {{baseUrl_property}}/api/v1/properties/search
Content-Type: application/json

{
  "configurationId": {{configurationId}},
  "keyword": "office",
  "pageNumber": 1,
  "pageSize": 20
}
```


---

### 1.2 Get Total by Filter

Get total count of properties matching filter criteria.


---

### 1.3 Get Featured Listings

Get featured property listings.

**Postman Example**:

```http
GET {{baseUrl_property}}/api/v1/properties/featured?configurationId={{configurationId}}
```


---

### 1.4 Get Property by ID / Hash / Slug / Preview

All of these endpoints are **public**.

**Postman Example**:

```http
GET {{baseUrl_property}}/api/v1/properties/123
GET {{baseUrl_property}}/api/v1/properties/hash/abc123
GET {{baseUrl_property}}/api/v1/properties/slug/downtown-office-tower
GET {{baseUrl_property}}/api/v1/properties/123/preview
```


---

### 1.5 Get Property by GUID


---

### 1.6 My Property List (Requires Auth)

Get properties for the current user (my listings).


---

### 1.7 Highlights (Public)

Get property highlights (child-site compatibility).


---

### 1.8 Admin Property CRUD (Requires Admin Role)

Create, update, delete property.


---

## 2. Property Favorites

Base route: `api/v1/properties`

### 2.1 Add/Remove Favorite (Public)

Add or remove a property from a user's favorites.


---

### 2.2 Get Favorite Properties (Requires Auth)

Get a user's favorite properties.


---

## 3. Property Interactions (Public)

Base route: `api/v1/properties`

All endpoints in this controller are `[AllowAnonymous]`, but **tour-sharing** uses configuration headers.

### 3.1 Share Property


---

### 3.2 Contact Property


---

### 3.3 Record Page View


---

### 3.4 Request Inquire


---

### 3.5 Tour Sharing (Uses Configuration Header)

Share a property tour request with agents.


---

## 4. User Access & Property Privacy

### 4.1 Check User Page Access

Base route: `api/v1/user-access`


---

### 4.2 Check Property Privacy Access

Base route: `api/v1/property-privacy`


---

## 5. Agents

Base route: `api/v1/agents`

All endpoints in `AgentController` are `[AllowAnonymous]`.

### 5.1 Get Agents


---

### 5.2 Get Agent by Username


---

### 5.3 Get Agents for Child Site


---

## 6. Azure Search Index (Maintenance)

Base route: `api/v1/index`

These endpoints are currently `[AllowAnonymous]` but are typically **admin/maintenance** operations. In production, consider protecting them with JWT or API key.

### 6.1 Upload Properties to Index


---

### 6.2 Upload Users to Index


---

## 7. Postman Setup

Recommended Postman environment variables for PropertyService:

```json
{
  "baseUrl_property": "http://localhost:5281",
  "jwtToken": "<jwt-token-from-authservice>",
  "configurationId": 1
}
```

Then:

- For **public endpoints**, send only `Content-Type: application/json`.
- For endpoints that require **ConfigurationId**, add `X-Configuration-Id: {{configurationId}}`.
- For **JWT-protected endpoints** (`[Authorize]` / admin), add `Authorization: Bearer {{jwtToken}}`.


