# Multi-stage Dockerfile for .NET 8.0 microservices
# This is a base Dockerfile that can be used by all microservices
# Each microservice should have its own Dockerfile that extends this or uses similar pattern

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy solution and project files for restore
COPY ["Microservices/Shared/Datum.Shared.Api/Datum.Shared.Api.csproj", "Microservices/Shared/Datum.Shared.Api/"]
COPY ["Microservices/Shared/Datum.Shared.Behaviors/Datum.Shared.Behaviors.csproj", "Microservices/Shared/Datum.Shared.Behaviors/"]
COPY ["Microservices/Shared/Datum.Shared.KeyVault/Datum.Shared.KeyVault.csproj", "Microservices/Shared/Datum.Shared.KeyVault/"]
COPY ["Microservices/Shared/Datum.Shared.Domain/Datum.Shared.Domain.csproj", "Microservices/Shared/Datum.Shared.Domain/"]
COPY ["Microservices/Shared/Datum.Shared.Infrastructure/Datum.Shared.Infrastructure.csproj", "Microservices/Shared/Datum.Shared.Infrastructure/"]
COPY ["Microservices/Shared/Datum.Shared.Application/Datum.Shared.Application.csproj", "Microservices/Shared/Datum.Shared.Application/"]
COPY ["Microservices/Shared/Datum.Shared.Caching/Datum.Shared.Caching.csproj", "Microservices/Shared/Datum.Shared.Caching/"]

# Restore shared projects
RUN dotnet restore "Microservices/Shared/Datum.Shared.Api/Datum.Shared.Api.csproj"
RUN dotnet restore "Microservices/Shared/Datum.Shared.Behaviors/Datum.Shared.Behaviors.csproj"
RUN dotnet restore "Microservices/Shared/Datum.Shared.KeyVault/Datum.Shared.KeyVault.csproj"
RUN dotnet restore "Microservices/Shared/Datum.Shared.Domain/Datum.Shared.Domain.csproj"
RUN dotnet restore "Microservices/Shared/Datum.Shared.Infrastructure/Datum.Shared.Infrastructure.csproj"
RUN dotnet restore "Microservices/Shared/Datum.Shared.Application/Datum.Shared.Application.csproj"
RUN dotnet restore "Microservices/Shared/Datum.Shared.Caching/Datum.Shared.Caching.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src"

FROM build AS publish
ARG SERVICE_NAME
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Microservices/${SERVICE_NAME}/${SERVICE_NAME}.API/${SERVICE_NAME}.API.csproj" \
    -c ${BUILD_CONFIGURATION} \
    -o /app/publish \
    --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "${SERVICE_NAME}.API.dll"]

