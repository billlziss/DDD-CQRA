# AuthService API Documentation

Complete API documentation for AuthService, including authentication, user management, configuration/tenant resolution, password management, and OTP verification.

## Base Information

- **Base URL**: `http://localhost:5058` (HTTPS: `https://localhost:7259`)
- **Swagger UI**: `http://localhost:5058/swagger`
- **API Version**: `v1`
- **API Categories**: 🌐 **Open APIs** (authentication, tenant resolution) + 🔑 **JWT Auth APIs** (user management)

## API Categories

### 🌐 Open APIs
**Requires**: No authentication (or activation key + site URL for tenant resolution)

These endpoints are publicly accessible for authentication and tenant resolution.

**Endpoints**:
- Authentication API (login, register, refresh token, validate token)
- Tenant Resolution API (`/api/v1/configuration/resolve`)
- Password Management API (forgot password, reset password)
- OTP Verification API


### 🔑 JWT Auth APIs
**Requires**: `Authorization: Bearer <jwt-token>` header

These endpoints require a valid JWT token from AuthService.

**Endpoints**:
- User Management API (get user info, update user)
- Logout API


## 1. Authentication API

### 1.1 Register User

Register a new user account. Uses MD5 password hashing for backward compatibility.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!",
  "firstName": "John",
  "lastName": "Doe",
  "configurationId": 1,
  "isParentSiteUser": true
}
```

---

### 1.2 Login

Authenticate user and return JWT tokens.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!",
  "fingerprint": "device-fingerprint-hash",
  "apiContext": "parent",
  "configurationId": 1,
  "isSocialLogin": false
}
```

---

### 1.3 Refresh Token

Refresh access token using refresh token.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/auth/refresh
Content-Type: application/json

{
  "refreshToken": "{{refreshToken}}",
  "accessToken": "{{accessToken}}",
  "fingerprint": "device-fingerprint-hash"
}
```

---

### 1.4 Logout

Logout user and revoke refresh tokens. User ID is extracted from JWT claims.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/auth/logout?fingerprint=device-fingerprint-hash&apiContext=parent
Authorization: Bearer {{jwtToken}}
```

---

### 1.5 Validate Token

Validate access token (for other services to call).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/auth/validate
Content-Type: application/json

{
  "accessToken": "{{accessToken}}"
}
```

---

### 1.6 Get Current User

Get current user info from token. Token is extracted from Authorization header.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/auth/user
Authorization: Bearer {{jwtToken}}
```

---

### 1.7 Health Check

Health check endpoint.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/auth/health
```

---

## 2. Configuration/Tenant Resolution API

### 2.1 Resolve Tenant

Resolve tenant configuration by activation key and site URL. This endpoint replicates the child site's APIToken middleware functionality. Accepts activation key and site URL from request body or headers.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/configuration/resolve
Content-Type: application/json
activation_key: ABC123XYZ456
site_url: https://example.com

{
  "activationKey": "ABC123XYZ456",
  "siteUrl": "https://example.com"
}
```

---

### 2.2 Get Configuration by ID

Get configuration by ID.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/configuration/1
```

---

### 2.3 Validate Tenant

Validate tenant credentials (activation key + site URL). Returns true if valid, false otherwise.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/configuration/validate
Content-Type: application/json

{
  "activationKey": "ABC123XYZ456",
  "siteUrl": "https://example.com"
}
```

---

### 2.4 Activate Configuration

Activate a configuration by updating its ActiveDate. Corresponds to the active_plugin endpoint from datum_child_api.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/activate
Content-Type: application/json
site_url: https://example.com

{
  "activationKey": "ABC123XYZ456",
  "siteUrl": "https://example.com"
}
```

---

### 2.5 Add Page

Add page to plugin (updates ActiveDate). Corresponds to datum_child_api: POST /v1/add_page.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/add_page
Content-Type: application/json

{
  "activationKey": "ABC123XYZ456",
  "siteUrl": "https://example.com"
}
```

---

### 2.6 Check Activation Key

Check if an activation key is valid. Corresponds to the check-plugin-key endpoint from datum_child_api. Validates by activation key + site URL if both are provided, otherwise by activation key only.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/check-key?activation_key=ABC123XYZ456&site_url=https://example.com
```

---

### 2.7 Configuration Health Check

Health check endpoint for configuration service.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/configuration/health
```

---

## 3. Password Management API

### 3.1 Forgot Password

Request password reset (sends OTP via email).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/forgot-password
Content-Type: application/json

{
  "email": "user@example.com"
}
```

---

### 3.2 Verify One-Time Password

Verify one-time password for password reset.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/verify-onetime-password
Content-Type: application/json

{
  "user_id": 123,
  "onetime_password": "123456"
}
```

---

### 3.3 Resend One-Time Password

Resend one-time password for password reset.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/resend-onetime-password
Content-Type: application/json

{
  "user_id": 123
}
```

---

### 3.4 Reset Password

Reset password with new value.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/reset-password
Content-Type: application/json

{
  "user_id": 123,
  "password": "NewSecurePassword123!",
  "reenter_password": "NewSecurePassword123!",
  "user_ip": "192.168.1.1",
  "user_agent": "Mozilla/5.0..."
}
```

---

### 3.5 Change Password

Change password for authenticated user.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/change-password
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "current_password": "OldPassword123!",
  "new_password": "NewSecurePassword123!",
  "reenter_password": "NewSecurePassword123!"
}
```

---

## 4. OTP Verification API

### 4.1 Resend Mobile OTP

Resend mobile OTP for verification.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/resend-mobile-otp
Content-Type: application/json

{
  "user_id": 123,
  "mobile_phone": "+1234567890",
  "user_ip": "192.168.1.1",
  "user_agent": "Mozilla/5.0..."
}
```

---

### 4.2 Verify Mobile OTP

Verify mobile OTP code.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/verify-mobile-otp
Content-Type: application/json

{
  "user_id": 123,
  "otp": "123456",
  "user_ip": "192.168.1.1",
  "user_agent": "Mozilla/5.0...",
  "remember_me": true,
  "fingerprint": "device-fingerprint-hash"
}
```

---

### 4.3 Resend Email OTP

Resend email OTP for verification.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/resend-email-otp
Content-Type: application/json

{
  "user_id": 123,
  "email": "user@example.com",
  "user_ip": "192.168.1.1",
  "user_agent": "Mozilla/5.0..."
}
```

---

### 4.4 Verify Email OTP

Verify email OTP code.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/verify-email-otp
Content-Type: application/json

{
  "user_id": 123,
  "email": "user@example.com",
  "otp": "123456",
  "user_ip": "192.168.1.1",
  "user_agent": "Mozilla/5.0..."
}
```

---

## 5. Additional Endpoints (Placeholder/TODO)

The following endpoints are defined but return placeholder responses. They are marked as TODO in the codebase:

- `GET /api/v1/find/{token}` - Find user by password reset token
- `POST /api/v1/change-email` - Change email address
- `POST /api/v1/find-verification` - Verify email token
- `POST /api/v1/resend-email-verification` - Resend email verification link
- `POST /api/v1/check-email-token` - Check email token validity
- `POST /api/v1/user-agreement` - User agreement acceptance
- `POST /api/v1/profile` - Update user profile
- `POST /api/v1/user-login-id` - Login user by ID
- `POST /api/v1/check-mobile-valid` - Check mobile number validity
- `POST /api/v1/inquiry-email` - Send inquiry email

These endpoints currently return placeholder responses and will be implemented in future updates.

---

## Postman Collection Setup

### Environment Variables

Create a Postman environment with these variables:

```json
{
  "baseUrl": "http://localhost:5058",
  "jwtToken": "your-jwt-token-here",
  "refreshToken": "your-refresh-token-here",
  "accessToken": "your-access-token-here",
  "activationKey": "ABC123XYZ456",
  "siteUrl": "https://example.com",
  "userId": "123",
  "email": "user@example.com"
}
```

### Pre-request Script (for JWT Token)

To automatically get a JWT token, add this to a pre-request script:

```javascript
// Get JWT token from login
if (!pm.environment.get("jwtToken")) {
    pm.sendRequest({
        url: pm.environment.get("baseUrl") + '/api/v1/auth/login',
        method: 'POST',
        header: {
            'Content-Type': 'application/json'
        },
        body: {
            mode: 'raw',
            raw: JSON.stringify({
                email: pm.environment.get("email"),
                password: "YourPassword123!"
            })
        }
    }, function (err, res) {
        if (!err && res.code === 200) {
            var jsonData = res.json();
            pm.environment.set("jwtToken", jsonData.tokens.accessToken);
            pm.environment.set("refreshToken", jsonData.tokens.refreshToken);
        }
    });
}
```

---

## Error Responses

All endpoints may return these error responses:

### 400 Bad Request
```json
{
  "error": "Validation failed: Email is required"
}
```

### 401 Unauthorized
```json
{
  "error": "Invalid credentials"
}
```

### 403 Forbidden
```json
{
  "error": "Access denied"
}
```

### 404 Not Found
```json
{
  "error": "User not found"
}
```

### 500 Internal Server Error
```json
{
  "error": "An error occurred while processing your request"
}
```

---

## Authentication Flow

### Standard Login Flow

1. **Register** (optional): `POST /api/v1/auth/register`
2. **Login**: `POST /api/v1/auth/login` → Receive `accessToken` and `refreshToken`
3. **Use Access Token**: Include `Authorization: Bearer <accessToken>` in subsequent requests
4. **Refresh Token**: When access token expires, use `POST /api/v1/auth/refresh`
5. **Logout**: `POST /api/v1/auth/logout` to revoke tokens

### Tenant Resolution Flow (Child Sites)

1. **Resolve Tenant**: `POST /api/v1/configuration/resolve` with `activation_key` and `site_url`
2. **Get Configuration ID**: Extract `configurationId` from response
3. **Login with Configuration**: `POST /api/v1/auth/login` with `configurationId` in request
4. **Use Tokens**: Access token will include `configuration_id` claim

---

## JWT Token Structure

JWT tokens contain the following claims:

- `sub` or `id`: User ID
- `email`: User email address
- `role`: User roles (array)
- `configuration_id`: Configuration/tenant ID (if applicable)
- `exp`: Token expiration time
- `iat`: Token issued at time

---

## Multi-Tenancy

AuthService supports multi-tenancy through Configuration/tenant resolution:

- **Parent Site**: Users without `configurationId` or with `isParentSiteUser = true`
- **Child Sites**: Users with `configurationId` from tenant resolution
- **Activation Key**: Unique key per tenant for identification
- **Site URL**: Tenant's site URL for validation

### Tenant Resolution Headers

For child site requests, include:
- `activation_key`: Tenant activation key
- `site_url`: Tenant site URL

These can be passed in:
- Request headers
- Request body (for POST requests)
- Query parameters (for GET requests)

---

## Notes

1. **Password Hashing**: Uses MD5 for backward compatibility with existing system
2. **Token Expiration**: Access tokens typically expire in 60 minutes (configurable)
3. **Refresh Tokens**: Should be stored securely and used to obtain new access tokens
4. **Fingerprint**: Device fingerprint helps track devices and prevent token theft
5. **API Context**: Use `"parent"` for parent site, `"child"` for child sites
6. **Configuration Validation**: Child site logins require valid, active configuration
7. **OTP Expiration**: OTP codes typically expire after 10 minutes
8. **Rate Limiting**: Consider implementing rate limiting for authentication endpoints

---

**Last Updated**: 2024  
**Service Version**: v1  
**Status**: Active ✅

