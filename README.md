# Toll Plaza Management System

Modular monolith backend built with ASP.NET Core and EF Core for managing toll plaza operations, vehicle entries, and toll fee processing.

The system records toll transactions, calculates fees based on vehicle type, supports tenant-aware toll plazas, and exposes REST APIs for operational use.

---

# Architecture

The solution follows a **modular monolith** architecture with clear separation between:

* API composition layer
* Infrastructure/persistence
* Feature modules
* Shared contracts and abstractions

```text
TollSystem.Api
    ├── TollSystem.Infrastructure
    ├── TollSystem.TollManagement
    ├── TollSystem.Pricing
    ├── TollSystem.VehicleDetection
    └── TollSystem.Shared
```

## Request Flow

```text
Controller
   → Application Service
      → Repository Abstraction
         → EF Core Repository
            → SQLite Database
```

---

# Solution Structure

| Project                       | Responsibility                                                    |
| ----------------------------- | ----------------------------------------------------------------- |
| `TollSystem.Api`              | ASP.NET Core host, middleware, Swagger, dependency injection      |
| `TollSystem.Infrastructure`   | EF Core DbContext, repositories, migrations, SQLite persistence   |
| `TollSystem.TollManagement`   | Core toll domain, entities, services, DTOs, validators            |
| `TollSystem.Pricing`          | Toll fee calculation logic                                        |
| `TollSystem.VehicleDetection` | Vehicle detection abstractions and implementations                |
| `TollSystem.Shared`           | Shared contracts, base interfaces, enums, repository abstractions |

---

# Project References

Each project declares dependencies via `<ProjectReference>` in its `.csproj`. The graph below reflects **`TollSystem.slnx`** only (the active solution).

## Reference graph

```text
                         ┌─────────────────┐
                         │     Shared      │
                         └────────┬────────┘
                ┌────────────────┼────────────────┐
                ▼                ▼                ▼
        ┌───────────────┐ ┌──────────────┐
        │    Pricing    │ │ VehicleDet.  │
        └───────┬───────┘ └──────┬───────┘
                └────────┬───────┘
                         ▼
                ┌─────────────────┐
                │ TollManagement  │
                └────────┬────────┘
                         ▼
                ┌─────────────────┐
                │ Infrastructure  │
                └────────┬────────┘
                         ▼
                ┌─────────────────┐
                │ TollSystem.Api  │  (also refs Pricing & VehicleDetection directly)
                └─────────────────┘
```

## Per-project references

| Project | References |
| ------- | ---------- |
| **Shared** | *(none — leaf project)* |
| **TollSystem.Pricing** | Shared |
| **TollSystem.VehicleDetection** | Shared |
| **TollSystem.TollManagement** | Shared, Pricing, VehicleDetection |
| **TollSystem.Infrastructure** | Shared, TollManagement |
| **TollSystem.Api** | Shared, Infrastructure, TollManagement, Pricing, VehicleDetection |

### Why Api references Pricing and VehicleDetection directly

`TollSystem.Api` is the **composition root**. It registers `ITollFeeCalculator` and `IVehicleDetectionService` in `DependencyInjection.cs`, so it needs a direct project reference to those assemblies—not only a transitive reference through TollManagement.

### Transitive dependencies (compile-time)

| If you reference… | You also get (transitively) |
| ----------------- | --------------------------- |
| TollManagement | Shared, Pricing, VehicleDetection |
| Infrastructure | Shared, TollManagement, Pricing, VehicleDetection |
| Api | All projects in the solution |

Infrastructure does **not** reference Pricing or VehicleDetection directly; it only needs TollManagement for entities and repository interfaces.

## Inspect references locally

List project references for the whole solution:

```bash
dotnet list TollSystem.slnx reference
```

List package and project references for one project:

```bash
dotnet list TollSystem.Api/TollSystem.Api.csproj reference
```

PowerShell — scan all `.csproj` files:

```powershell
Get-ChildItem -Recurse -Filter *.csproj | ForEach-Object {
  Write-Host "`n=== $($_.Name) ===" -ForegroundColor Cyan
  Select-String -Path $_.FullName -Pattern 'ProjectReference' | ForEach-Object { $_.Line.Trim() }
}
```

## Legacy `TollPlaza/` project (not in solution)

A separate **`TollPlaza/TollSystem.csproj`** exists but is **not** included in `TollSystem.slnx`. It still points at old folder names and should not be used as the startup project:

| Intended target | Path in legacy csproj |
| --------------- | --------------------- |
| VehicleDetection | `..\TollSystem.Module.VehicleDetection\` *(folder is `TollSystem.VehicleDetection`)* |
| TollManagement | `..\TollSystem.Modules.TollManagement\` *(folder is `TollSystem.TollManagement`)* |

Use **`TollSystem.Api`** as the startup project.

---

# Tech Stack

| Area         | Technology                   |
| ------------ | ---------------------------- |
| Runtime      | .NET 10                      |
| Framework    | ASP.NET Core                 |
| ORM          | Entity Framework Core 10     |
| Database     | SQLite                       |
| Validation   | FluentValidation             |
| API Docs     | Swagger / Swashbuckle        |
| Logging      | Microsoft.Extensions.Logging |
| Architecture | Modular Monolith             |

---

# Features

## Toll Log Management

* Create toll transactions
* Retrieve toll logs
* Tenant-aware toll filtering
* Automatic timestamping

## Pricing Engine

* Vehicle-based toll fee calculation
* Official vehicle exemptions

## Vehicle Detection

* Manual detection support
* Extensible detection abstraction

## Persistence Features

* SQLite persistence
* EF Core migrations
* Soft delete support
* Audit tracking
* Generic repository pattern
* Unit of Work pattern

## API Features

* Swagger/OpenAPI support
* Global exception handling
* Validation middleware
* CamelCase JSON responses
* Enum string serialization

---

# Core Concepts

## Tenant Isolation

The system supports plaza-level tenant isolation through:

* `ITenantProvider`
* `ITenantEntity`
* Repository-level tenant filtering

Every toll transaction is associated with a toll plaza.

---

## Soft Delete

Entities implementing `ISoftDeletableEntity` are not physically removed from the database.

Instead:

* `IsDeleted = true`
* `DeletedOnUtc` is populated

Global query filters exclude deleted records automatically.

---

## Audit Tracking

Auditable entities automatically track:

* `CreatedOnUtc`
* `LastModifiedOnUtc`

---

## Repository Pattern

Feature modules depend on abstractions:

```text
IRepository<TEntity>
IUnitOfWork
```

EF Core implementations remain isolated inside Infrastructure.

---

# Getting Started

## Prerequisites

Install:

* .NET 10 SDK
* SQLite tools (optional)
* EF Core CLI tools (optional)

Install EF CLI:

```bash
dotnet tool install --global dotnet-ef
```

---

# Clone Repository

```bash
git clone <your-repository-url>
cd TollPlaza
```

---

# Restore Packages

```bash
dotnet restore TollSystem.slnx
```

---

# Build Solution

```bash
dotnet build TollSystem.slnx
```

---

# Run API

```bash
dotnet run --project TollSystem.Api
```

Default endpoints:

| Protocol | URL                    |
| -------- | ---------------------- |
| HTTPS    | https://localhost:7007 |
| HTTP     | http://localhost:5121  |

Swagger UI:

```text
https://localhost:7007/swagger
```

---

# Database

The application uses SQLite.

Default database file:

```text
tollsystem.db
```

Connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=tollsystem.db;Cache=Shared"
}
```

---

# Migrations

## Add Migration

```bash
dotnet ef migrations add InitialCreate \
  --project TollSystem.Infrastructure \
  --startup-project TollSystem.Api
```

## Apply Migration

```bash
dotnet ef database update \
  --project TollSystem.Infrastructure \
  --startup-project TollSystem.Api
```

Migrations are also applied automatically during startup.

---

# API Endpoints

## Get Toll Logs

```http
GET /api/logs
```

Returns toll logs ordered by newest first.

---

## Create Toll Log

```http
POST /api/logs
```

Example request:

```json
{
  "licensePlate": "UK07AB1234",
  "vehicleType": "Car",
  "isOfficialVehicle": false
}
```

---

# Development Notes

## Middleware

The API uses global exception handling middleware for:

* validation errors
* not found errors
* generic server errors

All responses return standardized JSON payloads.

---

## JSON Serialization

Configured globally:

* camelCase properties
* string enums

---

## Seed Data

On startup the application automatically:

* creates database if missing
* applies migrations
* seeds default toll plaza
* inserts sample toll log when database is empty

---

# Local Development Workflow

## Recommended Startup Flow

```bash
dotnet restore
dotnet build
dotnet run --project TollSystem.Api
```

---

## Reset Database

Delete:

```text
tollsystem.db
```

Then restart the API.

Seed data will regenerate automatically.

---

# Configuration

## appsettings.json

| Key                                   | Purpose                     |
| ------------------------------------- | --------------------------- |
| `ConnectionStrings:DefaultConnection` | SQLite database connection  |
| `Logging`                             | Logging configuration       |
| `AllowedHosts`                        | ASP.NET Core host filtering |

Override connection string:

```bash
set ConnectionStrings__DefaultConnection=Data Source=C:\data\tolls.db
```

---

# Authentication

Authentication is currently NOT implemented.

All endpoints are publicly accessible.

Future implementations may include:

* JWT authentication
* API keys
* claim-based tenant resolution

---

# Known Limitations

* No frontend/UI included
* No automated tests currently
* SQLite not ideal for high-concurrency production systems
* Manual vehicle detection only

---

# Future Improvements

* JWT authentication and authorization
* Automated integration testing
* ANPR/Camera-based vehicle detection
* Configurable pricing engine
* Redis caching
* Background processing
* OpenTelemetry integration
* Docker support

---

# Repository Layout

```text
TollSystem.slnx

Shared/
TollSystem.Api/
TollSystem.Infrastructure/
TollSystem.TollManagement/
TollSystem.Pricing/
TollSystem.VehicleDetection/
```

---

# License

Internal project / educational use unless otherwise specified.
