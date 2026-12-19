# DocumentService API Documentation

Complete API documentation for DocumentService, including agreements, document vault, PDF extraction, and maintenance operations.

## Base Information

- **Base URL**: `http://localhost:5002` (HTTPS: `https://localhost:7002`)
- **Swagger UI**: `http://localhost:5002/swagger`
- **API Version**: `v1`
- **API Categories**: 🔑 **JWT Auth APIs** (most endpoints) + 🌐 **Open APIs** (maintenance)

## API Categories

### 🔑 JWT Auth APIs
**Requires**: `Authorization: Bearer <jwt-token>` header

These endpoints require a valid JWT token. The token is validated against AuthService.


**Endpoints**:
- Agreements API (sign, get, get access requests, generate zip)
- Document Vault API (get structure, check access, get downloads, validate blobs)
- PDF Extraction API (extract property data)

### 🌐 Open APIs
**Requires**: No authentication

These endpoints are publicly accessible for maintenance operations.


**Endpoints**:
- Maintenance API (cleanup temp files)

## Important Notes

1. **JWT Token Validation**: All JWT tokens are validated against AuthService's `/api/auth/validate` endpoint.

2. **Token Format**: Use `Authorization: Bearer <token>` header format.

3. **Token Expiration**: Tokens expire after a set period. Use refresh token endpoint in AuthService to get a new token.

---

## 1. Agreements API

### 1.1 Sign Agreement/NDA

Sign a confidential agreement/NDA for a property.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/agreements/sign
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "propertyId": 123,
  "userName": "John Doe",
  "userEmail": "john.doe@example.com",
  "companyName": "Acme Corp",
  "userAddress": "123 Main St, City, State 12345",
  "signature": "John Doe",
  "configurationId": 1,
  "propertyName": "Downtown Office Building"
}
```

---

### 1.2 Get Agreement Details

Get agreement/NDA details for a user and property.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/agreements/123?includePdfUrl=true
Authorization: Bearer {{jwtToken}}
```

---

### 1.3 Request OM (Offering Memorandum) Access

Request access to Offering Memorandum documents for a directory.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/agreements/om-access/request
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "propertyId": 123,
  "directoryId": 5,
  "userEmail": "john.doe@example.com",
  "industryRoleId": 2,
  "configurationId": 1
}
```

---

### 1.4 Approve OM Access Request

Approve an OM access request (Admin only).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/agreements/om-access/10/approve
Authorization: Bearer {{jwtToken}}
```

---

### 1.5 Request Due Diligence Access

Request Due Diligence access for a property. Requires NDA to be signed first.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/agreements/dd-access/request
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "propertyId": 123,
  "configurationId": 1
}
```

---

### 1.6 Approve Due Diligence Access

Approve a Due Diligence access request (Admin only).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/agreements/dd-access/approve
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "userId": 456,
  "propertyId": 123
}
```

---

### 1.7 Get Access Requests

Get all access requests (OM and DD) for a property (Admin only).

**Postman Example**:
```
GET {{baseUrl}}/api/v1/agreements/access-requests/123?accessType=OM&status=Requested&page=1&pageSize=20
Authorization: Bearer {{jwtToken}}
```

---

### 1.8 Download Existing CA

Download an existing signed confidential agreement.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/agreements/download-existing-ca
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "docId": "abc123xyz456"
}
```

---

### 1.9 CA Property Tracking

Track when a user accesses a property's confidential agreement.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/agreements/ca-property-tracking
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "propertyId": 123
}
```

---

### 1.10 Validate Agreement Blobs

Validate agreement PDFs exist in blob storage (Admin only).

**Postman Example**:
```
GET {{baseUrl}}/api/v1/agreements/validate-blobs?page=1&pageSize=100
Authorization: Bearer {{jwtToken}}
```

---

### 1.11 Create CA Sign Blob Storage

Create missing CA signed documents in blob storage (Admin only).

**Postman Example**:
```
GET {{baseUrl}}/api/v1/agreements/create-ca-sign-blobstorage?docIds=abc123&docIds=def789
Authorization: Bearer {{jwtToken}}
```

---

### 1.12 Health Check

Health check endpoint.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/agreements/health
```

---

## 2. Document Vault API

### 2.1 Get Document Vault Structure

Get document vault structure for a property with directories and files based on user's access level.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/documents/vault/123?configurationId=1&includeFiles=true
Authorization: Bearer {{jwtToken}}
```

---

### 2.2 Get Access Status

Get user's access status for a property (NDA, DD approval, OM access).

**Postman Example**:
```
GET {{baseUrl}}/api/v1/documents/access-status/123?directoryId=5
Authorization: Bearer {{jwtToken}}
```

---

### 2.3 Check NDA Status

Check if user has signed NDA for a property.

**Postman Example**:
```
GET {{baseUrl}}/api/v1/documents/nda-status/123
Authorization: Bearer {{jwtToken}}
```

---

### 2.4 Track Document Download

Track when a user downloads documents from the vault.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/documents/track-download
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "propertyId": 123,
  "fileIds": [10, 11, 12],
  "filePath": "properties/123/public/document.pdf",
  "documentType": "Public",
  "deviceType": 1,
  "configurationId": 1
}
```

---

### 2.5 Get Document Downloads

Get document download history (Admin only).

**Postman Example**:
```
GET {{baseUrl}}/api/v1/documents/downloads?propertyId=123&page=1&pageSize=20
Authorization: Bearer {{jwtToken}}
```

---

### 2.6 Generate Zip with Documents

Generate a zip file containing multiple documents.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/documents/generate-zip
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "propertyUrlSlug": "downtown-office-building",
  "filePaths": [
    "properties/123/public/document1.pdf",
    "properties/123/public/document2.pdf"
  ]
}
```

---

### 2.7 Check Security Role Access

Check if user has access to OM or Due Diligence documents based on their role.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/documents/check-sequrity-role-access
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "propertyId": 123,
  "type": "Offering Memorandum"
}
```

---

### 2.8 Remove Zip File

Remove zip file from Azure blob storage.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/documents/zip-file-removed
Content-Type: application/json
Authorization: Bearer {{jwtToken}}

{
  "zipFileName": "temp-zips/downtown-office-building/documents_downtown-office-building_20240115103000.zip"
}
```

---

## 3. PDF Extraction API

### 3.1 Extract Property Data from PDF

Extract property data from a PDF using AI.

**Postman Example**:
```
POST {{baseUrl}}/api/v1/pdf/extract
Content-Type: multipart/form-data

file: [Select File] property-document.pdf
```

**cURL Example**:
```bash
curl -X POST "http://localhost:5002/api/v1/pdf/extract" \
  -F "file=@property-document.pdf"
```

---

## 4. Maintenance API

### 4.1 Cleanup Temp Files

Clean up expired temporary files from blob storage and local disk (Admin only).

**Postman Example**:
```
POST {{baseUrl}}/api/v1/maintenance/cleanup-temp-files
Authorization: Bearer {{jwtToken}}
```

---

## Postman Collection Setup

### Environment Variables

Create a Postman environment with these variables:

```json
{
  "baseUrl": "http://localhost:5002",
  "jwtToken": "your-jwt-token-here",
  "propertyId": "123",
  "userId": "456"
}
```

### Pre-request Script (for JWT Token)

If you need to automatically get a JWT token, add this to a pre-request script:

```javascript
// Get JWT token from AuthService
pm.sendRequest({
    url: 'http://localhost:5058/api/v1/auth/login',
    method: 'POST',
    header: {
        'Content-Type': 'application/json'
    },
    body: {
        mode: 'raw',
        raw: JSON.stringify({
            email: 'user@example.com',
            password: 'password'
        })
    }
}, function (err, res) {
    if (!err) {
        var jsonData = res.json();
        pm.environment.set("jwtToken", jsonData.data.token);
    }
});
```

---

## Error Responses

All endpoints may return these error responses:

### 400 Bad Request
```json
{
  "success": false,
  "data": null,
  "message": "Validation failed",
  "errors": [
    "PropertyId is required",
    "UserId must be greater than 0"
  ]
}
```

### 401 Unauthorized
```json
{
  "error": "User ID not found in token"
}
```

### 403 Forbidden
```json
{
  "success": false,
  "data": null,
  "message": "Access denied",
  "errors": ["Insufficient permissions"]
}
```

### 404 Not Found
```json
{
  "success": false,
  "data": null,
  "message": "Agreement not found",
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

## Access Levels

Document directories have the following access levels:

- **Public**: Accessible to all authenticated users
- **OM** (Offering Memorandum): Requires OM access approval
- **DueDiligence**: Requires NDA signed and DD access approval
- **HighSecurity**: Requires special permissions (not currently implemented)

---

## Notes

1. **JWT Token**: Most endpoints require a valid JWT Bearer token. Get the token from AuthService.
2. **User ID**: User ID is extracted from JWT token claims (`id`, `UserId`, or `sub`).
3. **SAS URLs**: Download URLs are SAS (Shared Access Signature) URLs with expiration times (typically 1 hour for documents, 24 hours for zip files).
4. **File Size Limits**: PDF extraction endpoint has a 50MB file size limit.
5. **Admin Role**: Some endpoints require the "Admin" role in the JWT token.
6. **Blob Storage**: All documents are stored in Azure Blob Storage with container names configured in appsettings.

---

**Last Updated**: 2024  
**Service Version**: v1  
**Status**: Active ✅

