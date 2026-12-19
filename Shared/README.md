# Datum.Shared NuGet Packages

Shared libraries for Datum microservices, published as NuGet packages to Azure Artifacts.

## Packages

| Package | Description |
|---------|-------------|
| **Datum.Shared.Domain** | DDD building blocks (domain events, aggregate roots, unit of work) |
| **Datum.Shared.Application** | Application layer (pagination, domain event notifications). Depends on Domain. |
| **Datum.Shared.Infrastructure** | Infrastructure (e.g. domain event dispatcher). Depends on Application, Domain. |
| **Datum.Shared.Api** | API infrastructure (Result pattern, base controller) |
| **Datum.Shared.Behaviors** | MediatR pipeline behaviors (validation, logging) |
| **Datum.Shared.KeyVault** | Azure Key Vault configuration extensions |
| **Datum.Shared.Caching** | Caching abstraction and IMemoryCache |

---

## Steps you need to do (Azure & CLI)

### 1. Create the Azure Artifacts NuGet feed

**Azure DevOps (browser):**

1. Go to your project → **Artifacts** → **Create feed**.
2. Name the feed (e.g. `DatumFeed` or `Datum-Shared`).
3. Choose visibility (organization or project).
4. Create the feed.

**Note the feed URL** (e.g. `https://pkgs.dev.azure.com/<YourOrg>/<YourProject>/_packaging/<FeedName>/nuget/v3/index.json`). You’ll use it in `nuget.config` and for `dotnet nuget add source`.

---

### 2. Update feed URL in the repo

Replace placeholders in these files with your org/project/feed name:

- **`Microservices/Shared/nuget.config`**  
  Replace `OrganizationName` and `FeedName` in the `DatumFeed` entry.

- **`Microservices/nuget.config`**  
  Same replacement for the `DatumFeed` entry.

Example (project-scoped feed):

```xml
<add key="DatumFeed" value="https://pkgs.dev.azure.com/MyOrg/MyProject/_packaging/DatumFeed/nuget/v3/index.json" protocolVersion="3" />
```

Organization-scoped:

```xml
<add key="DatumFeed" value="https://pkgs.dev.azure.com/MyOrg/_packaging/DatumFeed/nuget/v3/index.json" protocolVersion="3" />
```

---

### 3. First-time publish (get packages into the feed)

**Option A – Azure Pipeline (recommended)**

1. In Azure DevOps, create a **new pipeline**:
   - Use the YAML file: `Microservices/Infrastructure/azure-pipelines/shared-nuget-publish.yml`.
2. Set the pipeline variable **`NUGET_FEED_NAME`** to your feed name (e.g. `DatumFeed`).  
   For a project-scoped feed use `ProjectName/FeedName` (e.g. `MyProject/DatumFeed`).
3. Optionally set **`PACKAGE_VERSION`** (default is `1.0.0`).
4. Run the pipeline (manually or on push to `Microservices/Shared/**`).

The pipeline will pack and push in order: Domain → Application → Infrastructure → Api, Behaviors, KeyVault, Caching.

**Option B – CLI (manual)**

From the repo root, with the feed URL and auth set up:

```bash
# 1. Add feed and authenticate (use Azure Artifacts Credential Provider or PAT)
dotnet nuget add source "https://pkgs.dev.azure.com/<Org>/_packaging/<FeedName>/nuget/v3/index.json" --name DatumFeed

# 2. Go to Shared folder
cd Microservices/Shared
mkdir -p nupkgs

# 3. Pack and push in order (use 1.0.0 or your version)
V=1.0.0

dotnet pack Datum.Shared.Domain/Datum.Shared.Domain.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/Datum.Shared.Domain.*.nupkg --source DatumFeed --api-key az --skip-duplicate

dotnet restore Datum.Shared.sln
dotnet pack Datum.Shared.Application/Datum.Shared.Application.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/Datum.Shared.Application.*.nupkg --source DatumFeed --api-key az --skip-duplicate

dotnet restore Datum.Shared.sln
dotnet pack Datum.Shared.Infrastructure/Datum.Shared.Infrastructure.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/Datum.Shared.Infrastructure.*.nupkg --source DatumFeed --api-key az --skip-duplicate

dotnet pack Datum.Shared.Api/Datum.Shared.Api.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet pack Datum.Shared.Behaviors/Datum.Shared.Behaviors.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet pack Datum.Shared.KeyVault/Datum.Shared.KeyVault.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet pack Datum.Shared.Caching/Datum.Shared.Caching.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/*.nupkg --source DatumFeed --api-key az --skip-duplicate
```

In Azure Pipeline, use the built-in auth (e.g. `NuGetAuthenticate@1`) instead of `--api-key az` on the agent.

---

### 4. Consuming the packages in another project

**Add the feed** (if not already in a parent `nuget.config`):

```bash
dotnet nuget add source "https://pkgs.dev.azure.com/<Org>/<Project>/_packaging/<FeedName>/nuget/v3/index.json" --name DatumFeed
```

**Install packages:**

```bash
dotnet add package Datum.Shared.Domain --version 1.0.0
dotnet add package Datum.Shared.Application --version 1.0.0
dotnet add package Datum.Shared.Api --version 1.0.0
# add others as needed: Datum.Shared.Behaviors, Datum.Shared.KeyVault, Datum.Shared.Caching, Datum.Shared.Infrastructure
```

Or in the `.csproj`:

```xml
<PackageReference Include="Datum.Shared.Api" Version="1.0.0" />
<PackageReference Include="Datum.Shared.Behaviors" Version="1.0.0" />
<PackageReference Include="Datum.Shared.KeyVault" Version="1.0.0" />
<PackageReference Include="Datum.Shared.Application" Version="1.0.0" />
<PackageReference Include="Datum.Shared.Domain" Version="1.0.0" />
<PackageReference Include="Datum.Shared.Infrastructure" Version="1.0.0" />
<PackageReference Include="Datum.Shared.Caching" Version="1.0.0" />
```

**Pipeline:** Ensure the feed is available (e.g. `nuget.config` in repo with correct feed URL and a step like `NuGetAuthenticate@1` or restore that uses the feed).

---

## Versioning

- **Current version** is set in `Microservices/Shared/Directory.Build.props` (`<Version>1.0.0</Version>`).
- To release a new version: update `Version` in `Directory.Build.props` (e.g. `1.0.1`, `1.1.0`, `2.0.0`) and run the publish pipeline (or CLI steps) again.
- In the Azure pipeline you can override with variable **`PACKAGE_VERSION`** instead of changing the file.

---

## Building and packing locally

From `Microservices/Shared`:

```bash
# Restore (needs feed with Domain already published for Application/Infrastructure)
dotnet restore Datum.Shared.sln

# Build
dotnet build Datum.Shared.sln -c Release

# Pack all (output in nupkgs/)
dotnet pack Datum.Shared.sln -c Release -o nupkgs
```

**Note:** `Datum.Shared.Application` and `Datum.Shared.Infrastructure` depend on other Datum.Shared packages via NuGet. So the feed must already contain `Datum.Shared.Domain` (and for Infrastructure, `Datum.Shared.Application`) before restore will succeed. Publish Domain (and then Application) once using the steps above.
