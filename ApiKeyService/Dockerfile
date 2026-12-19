# Dockerfile for ApiKeyService
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Install curl for healthchecks and Azure CLI for Key Vault authentication
RUN apt-get update && \
    apt-get install -y --no-install-recommends \
    curl \
    ca-certificates \
    gnupg \
    lsb-release && \
    curl -sL https://aka.ms/InstallAzureCLIDeb | bash && \
    apt-get clean && \
    rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy shared projects first for better layer caching
COPY ["Shared/Datum.Shared.Api/Datum.Shared.Api.csproj", "Shared/Datum.Shared.Api/"]
COPY ["Shared/Datum.Shared.Behaviors/Datum.Shared.Behaviors.csproj", "Shared/Datum.Shared.Behaviors/"]
COPY ["Shared/Datum.Shared.KeyVault/Datum.Shared.KeyVault.csproj", "Shared/Datum.Shared.KeyVault/"]
COPY ["Shared/Datum.Shared.Domain/Datum.Shared.Domain.csproj", "Shared/Datum.Shared.Domain/"]
COPY ["Shared/Datum.Shared.Infrastructure/Datum.Shared.Infrastructure.csproj", "Shared/Datum.Shared.Infrastructure/"]
COPY ["Shared/Datum.Shared.Application/Datum.Shared.Application.csproj", "Shared/Datum.Shared.Application/"]
COPY ["Shared/Datum.Shared.Caching/Datum.Shared.Caching.csproj", "Shared/Datum.Shared.Caching/"]

# Copy ApiKeyService projects
COPY ["ApiKeyService/ApiKeyService.Domain/ApiKeyService.Domain.csproj", "ApiKeyService/ApiKeyService.Domain/"]
COPY ["ApiKeyService/ApiKeyService.Application/ApiKeyService.Application.csproj", "ApiKeyService/ApiKeyService.Application/"]
COPY ["ApiKeyService/ApiKeyService.Infrastructure/ApiKeyService.Infrastructure.csproj", "ApiKeyService/ApiKeyService.Infrastructure/"]
COPY ["ApiKeyService/ApiKeyService.API/ApiKeyService.API.csproj", "ApiKeyService/ApiKeyService.API/"]
COPY ["ApiKeyService/ApiKeyService.sln", "ApiKeyService/"]

# Restore dependencies using API project (solution includes Test projects not needed for Docker)
RUN dotnet restore "ApiKeyService/ApiKeyService.API/ApiKeyService.API.csproj"

# Copy everything else
COPY . .

# Build and publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# Restore again after all files are copied to ensure everything is up to date
RUN dotnet restore "ApiKeyService/ApiKeyService.API/ApiKeyService.API.csproj"
# Build the project (allow restore if needed to ensure all dependencies are resolved)
RUN dotnet build "ApiKeyService/ApiKeyService.API/ApiKeyService.API.csproj" \
    -c ${BUILD_CONFIGURATION}
# Publish the built project (use --no-build since we already built)
RUN dotnet publish "ApiKeyService/ApiKeyService.API/ApiKeyService.API.csproj" \
    -c ${BUILD_CONFIGURATION} \
    -o /app/publish \
    --no-build

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ApiKeyService.API.dll"]

