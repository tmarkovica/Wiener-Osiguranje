# PartnerManagement.API - Domain-Driven Design Architecture

## Overview
This is an ASP.NET Core Web API built with **Domain-Driven Design (DDD)** principles, serving as the backend for the PartnerManagement system.

## Architecture Layers

### 1. **Domain Layer** (`Domain/`)
Contains the core business logic and entities:
- **Entities**: `Partner`, `Policy` - Core domain models with business logic
- **Value Objects**: Encapsulate domain concepts
- **Enums**: `PartnerType` - Business enumeration
- **Specifications**: Query specifications for complex domain logic

**Key Principle**: Entities are rich domain objects with behavior, not just data containers.

### 2. **Application Layer** (`Application/`)
Orchestrates domain logic and handles cross-cutting concerns:
- **Services**: `PartnerApplicationService` - Use case implementations
- **DTOs**: `PartnerDto`, `CreatePartnerDto`, `PolicyDto` - Data transfer objects for API
- **Interfaces**: `IPartnerRepository`, `IDatabase` - Repository and data access abstractions

**Key Principle**: Application services are thin and delegate business logic to domain entities.

### 3. **Infrastructure Layer** (`Infrastructure/`)
Implements technical concerns and external dependencies:
- **Persistence**: `DatabaseService` - SQL Server connection management
- **Repositories**: `PartnerRepository` - Implements domain repository interfaces using Dapper

**Key Principle**: All infrastructure details are abstracted behind interfaces defined in the Application layer.

### 4. **Presentation Layer** (`Presentation/`)
Handles HTTP communication:
- **Controllers**: `PartnersController` - RESTful API endpoints

**Key Principle**: Controllers are thin, delegating to application services.

## Project Structure

```
PartnerManagement.API/
├── Domain/
│   ├── Entities/
│   │   ├── Partner.cs          # Aggregate root
│   │   ├── Policy.cs
│   │   └── PartnerType.cs      # Enumeration
│   ├── ValueObjects/
│   ├── Aggregates/
│   └── Specifications/
├── Application/
│   ├── Interfaces/
│   │   ├── IPartnerRepository.cs
│   │   └── IDatabase.cs
│   ├── Services/
│   │   └── PartnerApplicationService.cs
│   └── DTOs/
│       ├── PartnerDto.cs
│       ├── CreatePartnerDto.cs
│       └── PolicyDto.cs
├── Infrastructure/
│   ├── Persistence/
│   │   └── DatabaseService.cs
│   └── Repositories/
│       └── PartnerRepository.cs
├── Presentation/
│   └── Controllers/
│       └── PartnersController.cs
├── Program.cs                  # DI configuration
├── appsettings.json
└── appsettings.Development.json
```

## Key DDD Patterns Implemented

### Aggregate Root
`Partner` is the aggregate root that encapsulates all related entities and value objects. All access to the aggregate goes through the aggregate root.

```csharp
Partner partner = new Partner(
    "John", "Doe", "12345678901234567890", 
    PartnerType.Personal, "user@example.com", 
    "EXT12345", 'M');

partner.AddPolicy(policy);  // All operations through aggregate root
```

### Repository Pattern
`IPartnerRepository` abstracts data access, providing a collection-like interface:
- `GetByIdAsync()`
- `GetAllAsync()`
- `GetByExternalCodeAsync()`
- `AddAsync()`
- `UpdateAsync()`
- `DeleteAsync()`

### Application Services
`PartnerApplicationService` orchestrates use cases, coordinating domain objects:
- Receives DTOs from controllers
- Calls domain repositories
- Maps domain entities to DTOs
- Returns results to controllers

### Dependency Injection
All dependencies are injected through constructor, making the system testable and loosely coupled:

```csharp
services.AddScoped<IDatabase>(sp => new DatabaseService(connectionString));
services.AddScoped<IPartnerRepository, PartnerRepository>();
services.AddScoped<PartnerApplicationService>();
```

## API Endpoints

### Get All Partners
```
GET /api/partners
```

### Get Partner by ID
```
GET /api/partners/{id}
```

### Get Partner by External Code
```
GET /api/partners/external/{externalCode}
```

### Create Partner
```
POST /api/partners
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "partnerNumber": "12345678901234567890",
  "partnerTypeId": 1,
  "createdByUser": "admin@example.com",
  "externalCode": "EXT12345",
  "gender": "M"
}
```

### Update Partner
```
PUT /api/partners/{id}
```

### Delete Partner
```
DELETE /api/partners/{id}
```

## Configuration

Database connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PartnerManagement;Trusted_Connection=true;"
  }
}
```

Update the connection string for your environment.

## CORS Configuration

The API is configured to accept requests from any origin in development. Update the CORS policy in `Program.cs` for production:

```csharp
options.AddPolicy("AllowAll", policy =>
{
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader();
});
```

## Running the API

```bash
cd PartnerManagement.API
dotnet run
```

The API will be available at `https://localhost:5001` and Swagger UI at `https://localhost:5001/swagger`.

## Dependencies

- **Dapper**: Lightweight ORM for data access
- **System.Data.SqlClient**: SQL Server connectivity
- **ASP.NET Core 8.0**: Web framework

## Benefits of This Architecture

1. **Separation of Concerns**: Clear boundaries between business logic, application logic, and infrastructure
2. **Testability**: Dependencies can be mocked, making unit testing straightforward
3. **Maintainability**: Easy to locate and modify specific functionality
4. **Scalability**: New features can be added without affecting existing code
5. **Domain-Focused**: Business logic is expressed in the domain layer, not scattered across infrastructure
6. **Repository Pattern**: Data access is abstracted, making it easy to switch databases if needed
