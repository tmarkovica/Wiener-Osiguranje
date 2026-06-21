# Blazor Frontend Integration Guide

Now that you have the ASP.NET Core Web API running, you need to update your Blazor WebAssembly frontend to call this API instead of accessing the database directly.

## Update PartnerManagement (Blazor Frontend)

### 1. Create an HTTP Service Layer

Create a new file: `Services/PartnerHttpClient.cs`

```csharp
using PartnerManagement.Models;

namespace PartnerManagement.Services
{
    public class PartnerHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl = "https://localhost:5001/api";

        public PartnerHttpClient(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public async Task<List<Partner>> GetAllPartnersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/partners");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsAsync<List<Partner>>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error fetching partners: {ex.Message}");
                throw;
            }
        }

        public async Task<Partner?> GetPartnerByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/partners/{id}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsAsync<Partner>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error fetching partner: {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreatePartnerAsync(Partner partner)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{_apiBaseUrl}/partners", partner);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsAsync<int>();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error creating partner: {ex.Message}");
                throw;
            }
        }

        public async Task UpdatePartnerAsync(int id, Partner partner)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{_apiBaseUrl}/partners/{id}", partner);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error updating partner: {ex.Message}");
                throw;
            }
        }

        public async Task DeletePartnerAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_apiBaseUrl}/partners/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error deleting partner: {ex.Message}");
                throw;
            }
        }
    }
}
```

### 2. Update Program.cs to Use the HTTP Client

Replace the database service registration with the HTTP client:

```csharp
// Remove database service registration
// builder.Services.AddScoped<IDatabase>(sp => new DatabaseService(connectionString));

// Add HTTP client configuration
builder.Services
    .AddScoped(sp => new HttpClient 
    { 
        BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) 
    })
    .AddScoped<PartnerHttpClient>();

// Update the service registrations
builder.Services.AddScoped<PartnerService>();
// Remove DatabaseService, keep ValidatorService and PolicyService
```

### 3. Update PartnerService to Use HTTP Client

Modify `Services/PartnerService.cs`:

```csharp
using PartnerManagement.Models;

namespace PartnerManagement.Services
{
    public class PartnerService
    {
        private readonly PartnerHttpClient _httpClient;

        public PartnerService(PartnerHttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Partner>> GetAllPartnersAsync()
        {
            return await _httpClient.GetAllPartnersAsync();
        }

        public async Task<Partner?> GetPartnerByIdAsync(int id)
        {
            return await _httpClient.GetPartnerByIdAsync(id);
        }

        public async Task<int> CreatePartnerAsync(Partner partner)
        {
            return await _httpClient.CreatePartnerAsync(partner);
        }

        public async Task UpdatePartnerAsync(int id, Partner partner)
        {
            await _httpClient.UpdatePartnerAsync(id, partner);
        }

        public async Task DeletePartnerAsync(int id)
        {
            await _httpClient.DeletePartnerAsync(id);
        }
    }
}
```

## Running Both Applications

### Start the API
```bash
cd PartnerManagement.API
dotnet run
```
API runs on: `https://localhost:5001`

### Start the Blazor Frontend (in another terminal)
```bash
cd PartnerManagement
dotnet run
```
Frontend runs on: `https://localhost:7xxx` (check the output)

## Important Notes

1. **CORS**: The API already allows all origins in development. Update this for production.

2. **Connection String**: Make sure your SQL Server database is configured correctly in `PartnerManagement.API/appsettings.json`:
   ```json
   "DefaultConnection": "Server=YOUR_SERVER;Database=PartnerManagement;Trusted_Connection=true;"
   ```

3. **SSL/HTTPS**: The API uses HTTPS. If you encounter SSL certificate errors in development, you can ignore them by adding this to your Blazor app:
   ```csharp
   builder.Services.AddScoped<PartnerHttpClient>(sp =>
       new PartnerHttpClient(
           new HttpClient(
               new HttpClientHandler { ServerCertificateCustomValidationCallback = (m, c, ch, e) => true }
           ) 
           { BaseAddress = new Uri("https://localhost:5001") }
       )
   );
   ```

4. **Database**: The API expects the Partner and Policy tables to exist in SQL Server. Use the SQL scripts from `PartnerManagement/Data/InitializeDatabase.sql` to set up the database.

## Architecture Benefits

- **Separation of Concerns**: Frontend (Blazor) is completely separated from backend (API)
- **Scalability**: The API can be deployed separately and used by other clients
- **Security**: Database access is no longer exposed to the browser
- **Performance**: The API can be optimized for the frontend's needs
