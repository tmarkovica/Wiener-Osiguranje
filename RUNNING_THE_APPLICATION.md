# Running the PartnerManagement System - API + Blazor Frontend

## Prerequisites
- .NET 8.0 SDK installed
- SQL Server or SQL Server Express running
- Database created with the Partner and Policy tables

## Database Setup

Before running the applications, ensure your database is set up:

```sql
-- Create database if it doesn't exist
CREATE DATABASE IF NOT EXISTS PartnerManagement;

-- Create Partners table
CREATE TABLE Partners (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(255) NOT NULL,
    LastName NVARCHAR(255) NOT NULL,
    Address NVARCHAR(500),
    PartnerNumber NVARCHAR(20) NOT NULL UNIQUE,
    CroatianPIN NVARCHAR(11),
    PartnerTypeId INT NOT NULL,
    CreatedAtUtc DATETIME NOT NULL,
    CreatedByUser NVARCHAR(255) NOT NULL,
    IsForeign BIT NOT NULL,
    ExternalCode NVARCHAR(20) NOT NULL UNIQUE,
    Gender CHAR(1) NOT NULL
);

-- Create Policies table
CREATE TABLE Policies (
    Id INT PRIMARY KEY IDENTITY(1,1),
    PartnerId INT NOT NULL,
    PolicyNumber NVARCHAR(15) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    CreatedAtUtc DATETIME NOT NULL,
    FOREIGN KEY (PartnerId) REFERENCES Partners(Id) ON DELETE CASCADE
);
```

## Configuration

### Update API Connection String

Edit `PartnerManagement.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PartnerManagement;Trusted_Connection=true;"
  }
}
```

Replace `localhost` with your SQL Server instance name if different.

## Running Both Applications

### Option 1: Run in Separate Terminal Windows (Recommended)

**Terminal 1 - Start the API:**
```bash
cd PartnerManagement.API
dotnet run
```

Expected output:
```
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/2 GET https://localhost:5001/swagger/index.html
```

**Terminal 2 - Start the Blazor Frontend:**
```bash
cd PartnerManagement
dotnet run
```

Expected output:
```
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/2 GET https://localhost:7xxx/
```

### Option 2: Run from VS Code

1. Open the solution folder in VS Code
2. Press `Ctrl+Shift+D` to open the Run and Debug panel
3. Create a `.vscode/launch.json` if it doesn't exist:

```json
{
    "version": "0.2.0",
    "configurations": [
        {
            "name": "API",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build-api",
            "program": "${workspaceFolder}/PartnerManagement.API/bin/Debug/net8.0/PartnerManagement.API.dll",
            "args": [],
            "cwd": "${workspaceFolder}/PartnerManagement.API",
            "stopAtEntry": false,
            "console": "integratedTerminal"
        },
        {
            "name": "Blazor Frontend",
            "type": "coreclr",
            "request": "launch",
            "preLaunchTask": "build-blazor",
            "program": "${workspaceFolder}/PartnerManagement/bin/Debug/net8.0/PartnerManagement.dll",
            "args": [],
            "cwd": "${workspaceFolder}/PartnerManagement",
            "stopAtEntry": false,
            "console": "integratedTerminal"
        }
    ],
    "compounds": [
        {
            "name": "API + Blazor",
            "configurations": ["API", "Blazor Frontend"]
        }
    ]
}
```

4. Select "API + Blazor" from the Run dropdown and press F5

## Accessing the Applications

- **API Swagger Documentation**: https://localhost:5001/swagger
- **Blazor Frontend**: https://localhost:7xxx (check terminal output for exact port)

## Architecture Overview

```
┌─────────────────────────────────────┐
│   Blazor WebAssembly Frontend       │
│   (Browser - Client-Side)           │
│   - PartnerManagement               │
│   - Runs at localhost:7xxx          │
└────────────┬────────────────────────┘
             │
             │ HTTP Requests
             ↓
┌─────────────────────────────────────┐
│   ASP.NET Core Web API              │
│   (Server - Backend)                │
│   - PartnerManagement.API           │
│   - DDD Architecture                │
│   - Runs at https://localhost:5001  │
└────────────┬────────────────────────┘
             │
             │ SQL Queries
             ↓
┌─────────────────────────────────────┐
│   SQL Server Database               │
│   - PartnerManagement               │
│   - Partners & Policies tables      │
└─────────────────────────────────────┘
```

## API Endpoints

The Blazor frontend calls these endpoints:

- `GET /api/partners` - Get all partners
- `GET /api/partners/{id}` - Get partner by ID
- `GET /api/partners/external/{externalCode}` - Get by external code
- `POST /api/partners` - Create new partner
- `PUT /api/partners/{id}` - Update partner
- `DELETE /api/partners/{id}` - Delete partner

## Troubleshooting

### HTTPS Certificate Issues

If you see SSL certificate warnings:

1. Trust the .NET development certificate:
   ```bash
   dotnet dev-certs https --trust
   ```

2. Or bypass certificate validation in development (not recommended for production):
   ```csharp
   // In PartnerHttpClient.cs - already configured for development
   ```

### API Connection Issues

If the Blazor app can't connect to the API:

1. Verify the API is running: https://localhost:5001/swagger
2. Check the API URL in `PartnerHttpClient.cs` matches your API port
3. Ensure CORS is enabled in the API (already configured in `Program.cs`)

### Database Connection Issues

If the API can't connect to the database:

1. Verify SQL Server is running
2. Check the connection string in `PartnerManagement.API/appsettings.json`
3. Verify the PartnerManagement database exists
4. Run the SQL setup script provided above

### Port Already in Use

If a port is already in use:

1. Change the port in `launchSettings.json`
2. Or kill the process using that port:
   ```bash
   # Windows
   netstat -ano | findstr :5001
   taskkill /PID <PID> /F
   ```

## Development Workflow

1. Make changes to the API:
   - Update domain entities in `PartnerManagement.API/Domain/`
   - Update services in `PartnerManagement.API/Application/Services/`
   - Update controllers in `PartnerManagement.API/Presentation/Controllers/`

2. Make changes to the Blazor frontend:
   - Update components in `PartnerManagement/Components/`
   - Update pages in `PartnerManagement/Pages/`
   - Update services in `PartnerManagement/Services/`

3. The frontend will automatically call the new API methods via `PartnerHttpClient.cs`

## Performance Tips

- The API caches database connections
- The frontend caches partner data in component state
- Consider implementing pagination for large datasets
- Use the Swagger UI to test API endpoints directly

## Security Notes

- The CORS policy in development allows all origins - **update this for production**
- Connection strings should be stored in user secrets or environment variables in production
- Implement proper authentication and authorization (not included in this setup)
- Use environment-specific configuration files

## Additional Resources

- [API Architecture Documentation](PartnerManagement.API/DDD-ARCHITECTURE.md)
- [Blazor WebAssembly Documentation](https://docs.microsoft.com/en-us/aspnet/core/blazor)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core)
