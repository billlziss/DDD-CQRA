# ApiKeyService Tests

This directory contains comprehensive tests for the ApiKeyService microservice.

## Test Structure

```
Test/
├── Domain/              # Domain layer unit tests
│   ├── ApiKeyTests.cs
│   └── ScopeTests.cs
├── Application/         # Application layer tests (command/query handlers)
│   └── Commands/
│       └── CreateApiKeyCommandHandlerTests.cs
├── Infrastructure/      # Infrastructure layer tests (repositories)
│   └── Repositories/
│       └── ApiKeyRepositoryTests.cs
└── API/                 # API/Integration tests
    └── ApiKeysControllerTests.cs
```

## Running Tests

### Run all tests
```bash
dotnet test
```

### Run tests for a specific layer
```bash
dotnet test --filter FullyQualifiedName~Domain
dotnet test --filter FullyQualifiedName~Application
dotnet test --filter FullyQualifiedName~Infrastructure
dotnet test --filter FullyQualifiedName~API
```

### Run with code coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Test Coverage

### Domain Layer
- ✅ Entity creation and validation
- ✅ Business rule enforcement
- ✅ Value object validation
- ✅ Domain events

### Application Layer
- ✅ Command handlers
- ✅ Query handlers
- ✅ Service layer logic
- ✅ Validation

### Infrastructure Layer
- ✅ Repository implementations
- ✅ EF Core mappings
- ✅ Database operations

### API Layer
- ✅ Controller endpoints
- ✅ Request/response handling
- ✅ Authorization

## Test Frameworks

- **xUnit** - Testing framework
- **Moq** - Mocking framework
- **FluentAssertions** - Assertion library
- **InMemory Database** - For integration tests

## Notes

- Tests use in-memory database for infrastructure tests
- Mocks are used for external dependencies
- All tests are isolated and can run independently

