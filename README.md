| Develop | Stage | Production |
| - | - | - |
|  [![Build Status](https://dev.azure.com/Datumorg/Datum/_apis/build/status%2Fdatumorg.Microservices%20(18)?branchName=develop-test)](https://dev.azure.com/Datumorg/Datum/_build/latest?definitionId=18&branchName=develop-test) | [![Build Status](https://dev.azure.com/Datumorg/Datum/_apis/build/status%2Fdatumorg.Microservices%20(18)?branchName=staging)](https://dev.azure.com/Datumorg/Datum/_build/latest?definitionId=18&branchName=staging) | [![Build Status](https://dev.azure.com/Datumorg/Datum/_apis/build/status%2Fdatumorg.Microservices%20(18)?branchName=master)](https://dev.azure.com/Datumorg/Datum/_build/latest?definitionId=18&branchName=master) |

## Git workflow standards

For details about our branching and release process, see:
👉 [Git workflow Documentation](https://onestop.atlassian.net/wiki/spaces/DUXRE/pages/239108097/Git+workflow+standards)

# Datum Microservices

This repository contains all Datum microservices built with .NET 8 and following clean architecture principles.

## Services

- **AuthService** - Authentication and authorization
- **PropertyService** - Property management
- **ContentService** - Content and insights management
- **DocumentService** - Document and agreement management
- **ApiKeyService** - API key management

## Quick Start

### Option 1: Run with Docker
1. **Set up Docker and Key Vault**: See [docs/DOCKER_COMPLETE_GUIDE.md](docs/DOCKER_COMPLETE_GUIDE.md)
2. **Start all services**: `docker-compose up -d`
3. **Test health endpoints**: See [docs/DOCKER_COMPLETE_GUIDE.md#testing-health-endpoints](docs/DOCKER_COMPLETE_GUIDE.md#testing-health-endpoints)

### Option 2: Run Locally (Without Docker) - Faster for Development
1. **Run all services at once**: `.\run-all-services.ps1` (Windows) or `./run-all-services.sh` (Linux/Mac)
2. **Or run individually**: See [docs/RUN_LOCAL_WITHOUT_DOCKER.md](docs/RUN_LOCAL_WITHOUT_DOCKER.md)
3. **Test health endpoints**: All services run on same ports as Docker

## Documentation

All documentation is located in the [`docs/`](docs/) folder.

**Main Guide**: [docs/DOCKER_COMPLETE_GUIDE.md](docs/DOCKER_COMPLETE_GUIDE.md) - Complete Docker setup, Key Vault configuration, and operations guide.

For a full list of documentation, see [docs/README.md](docs/README.md).

## Service Ports

| Service | HTTP Port | Health Endpoint |
|---------|-----------|-----------------|
| AuthService | 5058 | http://localhost:5058/health |
| PropertyService | 5281 | http://localhost:5281/health |
| ContentService | 5001 | http://localhost:5001/health |
| DocumentService | 5002 | http://localhost:5002/health |
| ApiKeyService | 5003 | http://localhost:5003/health |

## Development

Each microservice follows clean architecture with:
- **Domain** - Business logic and entities
- **Application** - Use cases and business rules
- **Infrastructure** - Data access and external services
- **API** - Controllers and HTTP endpoints

## Prerequisites

- Docker Desktop or Docker Engine + Docker Compose
- Azure CLI (for Key Vault access)
- .NET 8 SDK (for local development)
