# Vodiči i Primjeri

## Primjer 1: Dodavanje Novog Polja u Partner Model

### 1. Ažuriraj Model

```csharp
// Models/Partner.cs
public class Partner
{
    // ... postojeća polja ...
    
    public string? PhoneNumber { get; set; } // Novo polje
    public DateTime? LastModifiedAtUtc { get; set; } // Novo polje
}
```

### 2. Kreiraj Database Migraciju

```sql
-- Data/Migrations/AddPhoneAndModifiedDate.sql
ALTER TABLE Partners ADD PhoneNumber NVARCHAR(20);
ALTER TABLE Partners ADD LastModifiedAtUtc DATETIME;
```

### 3. Ažuriraj PartnerService

```csharp
// Services/PartnerService.cs
public async Task UpdatePartnerAsync(Partner partner)
{
    using var connection = _database.GetConnection();
    partner.LastModifiedAtUtc = DateTime.UtcNow; // Automatski postavi
    
    await connection.ExecuteAsync(
        @"UPDATE Partners SET FirstName = @FirstName, ..., 
                             PhoneNumber = @PhoneNumber,
                             LastModifiedAtUtc = @LastModifiedAtUtc
          WHERE Id = @Id", partner);
}
```

### 4. Ažuriraj Validaciju

```csharp
// Services/ValidatorService.cs
public ValidationResult ValidatePartner(Partner partner)
{
    // ... postojeća validacija ...
    
    if (!string.IsNullOrEmpty(partner.PhoneNumber) && 
        partner.PhoneNumber.Length < 6)
        errors["PhoneNumber"] = "Telefonski broj mora biti najmanje 6 znakova";
}
```

### 5. Ažuriraj UI

```razor
// Pages/AddPartner.razor
<div class="form-group">
    <label for="phoneNumber">Telefonski Broj</label>
    <input type="tel" class="form-control" id="phoneNumber" 
           @bind="partner.PhoneNumber" placeholder="+385 1 123 4567">
</div>
```

## Primjer 2: Dodavanje Editiranja Partnera

### 1. Kreiraj Novu Stranicu

```razor
// Pages/EditPartner.razor
@page "/edit-partner/{id:int}"
@using PartnerManagement.Models
@using PartnerManagement.Services
@inject PartnerService PartnerService
@inject NavigationManager NavigationManager

<h1>Uredi Partnera</h1>

@if (partner != null)
{
    <form @onsubmit="SavePartner">
        <!-- Isti prikaz kao AddPartner.razor -->
    </form>
}

@code {
    [Parameter]
    public int Id { get; set; }
    
    private Partner? partner;
    
    protected override async Task OnInitializedAsync()
    {
        partner = await PartnerService.GetPartnerByIdAsync(Id);
    }
    
    private async Task SavePartner()
    {
        await PartnerService.UpdatePartnerAsync(partner!);
        NavigationManager.NavigateTo("/");
    }
}
```

### 2. Dodaj Button na Index.razor

```razor
<button class="btn btn-sm btn-warning" @onclick="() => NavigationManager.NavigateTo($'/edit-partner/{partner.Id}')" @onclick:stopPropagation="true">
    Uredi
</button>
```

## Primjer 3: Dodavanje Izvoza u Excel

```csharp
// Services/ExportService.cs
using OfficeOpenXml; // EPPlus NuGet paket

public class ExportService
{
    public byte[] ExportPartnersToExcel(List<Partner> partners)
    {
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Partneri");
        
        // Headers
        worksheet.Cells[1, 1].Value = "Ime i Prezime";
        worksheet.Cells[1, 2].Value = "Broj Partnera";
        worksheet.Cells[1, 3].Value = "Email";
        
        // Data
        for (int i = 0; i < partners.Count; i++)
        {
            worksheet.Cells[i + 2, 1].Value = partners[i].FullName;
            worksheet.Cells[i + 2, 2].Value = partners[i].PartnerNumber;
            worksheet.Cells[i + 2, 3].Value = partners[i].CreatedByUser;
        }
        
        return package.GetAsByteArray();
    }
}
```

## Primjer 4: Dodavanje Logiranja

```csharp
// Services/PartnerService.cs - sa Serilog

using Serilog;

public class PartnerService
{
    private readonly IDatabase _database;
    private readonly ILogger _logger;
    
    public PartnerService(IDatabase database, ILogger logger)
    {
        _database = database;
        _logger = logger;
    }
    
    public async Task<int> CreatePartnerAsync(Partner partner)
    {
        try
        {
            _logger.Information("Kreiram novog partnera: {@Partner}", partner);
            
            using var connection = _database.GetConnection();
            var id = await connection.ExecuteScalarAsync<int>(/* SQL */);
            
            _logger.Information("Partner kreiran sa ID: {PartnerId}", id);
            return id;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Greška pri kreiranju partnera: {@Partner}", partner);
            throw;
        }
    }
}
```

## Primjer 5: Unit Test

```csharp
// Tests/ValidatorServiceTests.cs
using xunit;

public class ValidatorServiceTests
{
    [Fact]
    public void ValidatePartner_WithInvalidEmail_ReturnsFalse()
    {
        var validator = new ValidatorService();
        var partner = new Partner
        {
            FirstName = "Jovan",
            LastName = "Jovanović",
            PartnerNumber = "12345678901234567890",
            PartnerTypeId = 1,
            CreatedByUser = "invalid-email",
            ExternalCode = "ABC1234567890",
            Gender = 'M'
        };
        
        var result = validator.ValidatePartner(partner);
        
        Assert.False(result.IsValid);
        Assert.Contains("email", result.Errors.Values.First(), 
            StringComparison.OrdinalIgnoreCase);
    }
    
    [Fact]
    public void ValidatePartner_WithValidData_ReturnsTrue()
    {
        var validator = new ValidatorService();
        var partner = new Partner
        {
            FirstName = "Jovan",
            LastName = "Jovanović",
            PartnerNumber = "12345678901234567890",
            PartnerTypeId = 1,
            CreatedByUser = "jovan@primjer.com",
            ExternalCode = "ABC1234567890",
            Gender = 'M'
        };
        
        var result = validator.ValidatePartner(partner);
        
        Assert.True(result.IsValid);
    }
}
```

## Best Practices

### 1. Always Validate Input
```csharp
// Validiraj prije spremanja
var validationResult = validator.ValidatePartner(partner);
if (!validationResult.IsValid)
    return validationResult;
```

### 2. Use async/await
```csharp
// ✓ Dobro
public async Task<List<Partner>> GetAllPartnersAsync()
{
    using var connection = _database.GetConnection();
    return (await connection.QueryAsync<Partner>("SELECT * FROM Partners")).ToList();
}

// ✗ Loše
public List<Partner> GetAllPartners()
{
    using var connection = _database.GetConnection();
    return connection.Query<Partner>("SELECT * FROM Partners").ToList();
}
```

### 3. Use Using Statements
```csharp
// ✓ Dobro - automatski zatvara konekciju
using var connection = _database.GetConnection();
var partners = await connection.QueryAsync<Partner>("SELECT * FROM Partners");

// ✗ Loše - može ostati otvoren
var connection = _database.GetConnection();
var partners = await connection.QueryAsync<Partner>("SELECT * FROM Partners");
```

### 4. Add Error Handling
```csharp
try
{
    await PartnerService.CreatePartnerAsync(partner);
}
catch (SqlException ex)
{
    _logger.Error(ex, "Database error");
    // Prikaži korisnik-friendly poruku
}
catch (Exception ex)
{
    _logger.Error(ex, "Unexpected error");
}
```

### 5. Use DTOs for External API
```csharp
public class PartnerDto
{
    public string FullName { get; set; }
    public string PartnerNumber { get; set; }
    // Samo potrebna polja
}
```

---

**Vodič ažuriran**: 2026-06-20
