# Microservices Configuration

This directory contains type-safe configuration classes for microservice URLs and settings.

## MicroservicesConfig

The `MicroservicesConfig` class provides strongly-typed access to microservice base URLs and settings.

### Configuration Structure

```json
{
  "Microservices": {
    "AuthService": {
      "BaseUrl": "https://authservice.example.com",
      "TimeoutSeconds": 30
    },
    "ApiKeyService": {
      "BaseUrl": "https://apikeyservice.example.com",
      "TimeoutSeconds": 30
    },
    "CompanyEnrichment": {
      "BaseUrl": "https://companyenrichment.example.com",
      "TimeoutSeconds": 60
    }
  }
}
```

### Usage

#### Option 1: Using IOptions<MicroservicesConfig> (Recommended)

```csharp
public class MyService
{
    private readonly MicroservicesConfig _config;
    
    public MyService(IOptions<MicroservicesConfig> config)
    {
        _config = config.Value;
    }
    
    public void CallAuthService()
    {
        var baseUrl = _config.AuthService?.BaseUrl;
        var timeout = _config.AuthService?.GetTimeout();
        // Use baseUrl and timeout...
    }
}
```

#### Option 2: Direct Configuration Access

```csharp
var config = configuration.GetSection(MicroservicesConfig.SectionName)
    .Get<MicroservicesConfig>();

var authServiceUrl = config?.AuthService?.BaseUrl;
var apiKeyServiceUrl = config?.ApiKeyService?.BaseUrl;
```

#### Option 3: Get Base URL by Name

```csharp
var config = configuration.GetSection(MicroservicesConfig.SectionName)
    .Get<MicroservicesConfig>();

var url = config?.GetBaseUrl("AuthService");
```

### Registration

The configuration is automatically registered when using `AddDatumAuthentication()` or `AddDatumAuthorization()` extension methods. For manual registration:

```csharp
services.Configure<MicroservicesConfig>(
    configuration.GetSection(MicroservicesConfig.SectionName));
```

### Benefits

1. **Type Safety**: Compile-time checking of property names
2. **IntelliSense**: Auto-completion in IDEs
3. **Validation**: Can add validation attributes if needed
4. **Consistency**: Same structure across all microservices
5. **Extensibility**: Easy to add new microservices or settings

