# Dockerfile for ContentService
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

# Copy ContentService projects
COPY ["ContentService/ContentService.Domain/ContentService.Domain.csproj", "ContentService/ContentService.Domain/"]
COPY ["ContentService/ContentService.Application/ContentService.Application.csproj", "ContentService/ContentService.Application/"]
COPY ["ContentService/ContentService.Infrastructure/ContentService.Infrastructure.csproj", "ContentService/ContentService.Infrastructure/"]
COPY ["ContentService/ContentService.API/ContentService.API.csproj", "ContentService/ContentService.API/"]
COPY ["ContentService/ContentService.sln", "ContentService/"]

# Restore dependencies
RUN dotnet restore "ContentService/ContentService.sln"

# Copy everything else
COPY . .

# Build and publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# Restore again after all files are copied to ensure everything is up to date
RUN dotnet restore "ContentService/ContentService.sln"
# Build the project (allow restore if needed to ensure all dependencies are resolved)
RUN dotnet build "ContentService/ContentService.API/ContentService.API.csproj" \
    -c ${BUILD_CONFIGURATION}
# Publish the built project (use --no-build since we already built)
RUN dotnet publish "ContentService/ContentService.API/ContentService.API.csproj" \
    -c ${BUILD_CONFIGURATION} \
    -o /app/publish \
    --no-build

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ContentService.API.dll"]

