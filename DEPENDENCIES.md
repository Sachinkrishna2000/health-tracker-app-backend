# HealthTrackerAPI - Dependencies and Requirements

## Project Configuration
- **Target Framework**: .NET 8
- **C# Version**: 12.0
- **Project Type**: ASP.NET Core Web API

## NuGet Package Dependencies

### Core Framework
- **Microsoft.AspNetCore.Authentication.JwtBearer** (8.0.26)
  - JWT bearer token authentication for securing API endpoints

### Entity Framework
- **Microsoft.EntityFrameworkCore.SqlServer** (8.0.26)
  - SQL Server database provider for Entity Framework Core
  
- **Microsoft.EntityFrameworkCore.Tools** (8.0.26)
  - Provides design-time tools for Entity Framework Core (Migrations, scaffolding)

### API Documentation
- **Swashbuckle.AspNetCore** (6.6.2)
  - Swagger/OpenAPI implementation for API documentation and testing

## System Requirements
- .NET 8 SDK or later
- SQL Server (for database operations)
- Visual Studio 2022 or VS Code with C# extension (recommended)

## How to Restore Dependencies

Navigate to the project directory and run:
```bash
dotnet restore
```

## How to Build

```bash
dotnet build
```

## How to Run

```bash
dotnet run
```

## Database Migrations

To create a new migration:
```bash
dotnet ef migrations add {MigrationName}
```

To apply migrations to the database:
```bash
dotnet ef database update
```

## Development Notes
- Ensure SQL Server is running and properly configured in `appsettings.json`
- JWT authentication is required for secured endpoints
- Swagger UI is available at `/swagger/index.html` when running in development mode
