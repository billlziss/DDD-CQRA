# AuthService Tests

This directory contains comprehensive tests for the AuthService microservice.

## Test Structure

```
Test/
├── Domain/              # Domain layer unit tests
│   ├── UserTests.cs
│   └── AuthTokenTests.cs
├── Application/         # Application layer tests (services, handlers)
│   └── Services/
│       └── TokenServiceTests.cs
└── Infrastructure/      # Infrastructure layer tests (repositories)
    └── Repositories/
        └── AuthTokenRepositoryTests.cs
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
```

### Run with code coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## Test Coverage

### Domain Layer
- ✅ User entity creation and validation
- ✅ AuthToken entity operations
- ✅ Business rule enforcement
- ✅ Value object validation

### Application Layer
- ✅ Token service (JWT generation/validation)
- ✅ Password service
- ✅ Command/query handlers
- ✅ Validation

### Infrastructure Layer
- ✅ Repository implementations
- ✅ EF Core mappings
- ✅ Database operations

## Test Frameworks

- **xUnit** - Testing framework
- **Moq** - Mocking framework
- **FluentAssertions** - Assertion library
- **InMemory Database** - For integration tests

## Notes

- Tests use in-memory database for infrastructure tests
- Mocks are used for external dependencies
- All tests are isolated and can run independently

