# Detaljne Upute za Instalaciju

## Sistemski Zahtjevi

- **OS**: Windows 10+, Linux, macOS
- **.NET**: 8.0 SDK ili novije
- **Baza Podataka**: SQL Server 2019+ ili SQL Server Express
- **RAM**: Minimum 2 GB
- **Disk**: Minimum 1 GB slobodnog prostora

## Korak 1: Provjera Zahtjeva

### Windows
```powershell
# Provjeri .NET verziju
dotnet --version

# Provjeri SQL Server
sqlcmd -S . -Q "SELECT @@VERSION"
```

### Linux/macOS
```bash
# Provjeri .NET verziju
dotnet --version

# Ako nema .NET-a, preuzmi sa:
# https://dotnet.microsoft.com/download/dotnet/8.0
```

## Korak 2: Inicijalizacija Baze Podataka

### Opcija A: SQL Server Management Studio (Windows)

1. Otvori SQL Server Management Studio
2. Spoji se na lokalnu SQL Server instancu
3. Otvori datoteku `Data/InitializeDatabase.sql`
4. Izvrši skriptu (F5 ili Ctrl+Shift+E)

### Opcija B: Command Line (sqlcmd)

```bash
sqlcmd -S localhost\SQLEXPRESS -i Data/InitializeDatabase.sql
```

### Opcija C: PowerShell

```powershell
$sqlScript = Get-Content "Data/InitializeDatabase.sql"
Invoke-Sqlcmd -ServerInstance "localhost\SQLEXPRESS" -Query $sqlScript
```

## Korak 3: Konfiguracija Aplikacije

### Provjeri Connection String

Otvori `appsettings.json` i provjeri connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=PartnerManagement;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

**Obavezni Parametri:**
- `Server`: Odakle se spaja SQL Server (`.\\SQLEXPRESS` za lokalnu Express instancu)
- `Database`: Naziv baze (`PartnerManagement`)
- `Trusted_Connection`: `true` za Windows autentifikaciju

**Primjeri za različite scenarije:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PartnerManagement;User Id=sa;Password=YourPassword;"
  }
}
```

Ili za SQL Server na drugom računalu:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=192.168.1.10;Database=PartnerManagement;User Id=admin;Password=YourPassword;"
  }
}
```

## Korak 4: Instalacija Paketa

```bash
cd PartnerManagement
dotnet restore
```

## Korak 5: Izgradnja Projekta

```bash
dotnet build
```

Ako ima greške, provjeri:
- Je li .NET SDK instaliran?
- Postoji li connection string u appsettings.json?
- Je li baza podataka inicijalizirana?

## Korak 6: Pokretanje Aplikacije

```bash
dotnet run
```

Očekivani output:
```
Now listening on: https://localhost:7223
Now listening on: http://localhost:5201
Application started. Press Ctrl+C to shut down.
```

## Korak 7: Pristup Aplikaciji

Otvori browser na:
- `https://localhost:7223` (preporučeno - HTTPS)
- `http://localhost:5201` (HTTP alternativa)

## Troubleshooting

### Problem: "Unable to locate the .NET Core SDK"

**Rješenje:**
```bash
dotnet --version
# Ako nema output-a, preuzmi SDK sa https://dotnet.microsoft.com/download
```

### Problem: "Cannot connect to database"

**Rješenje:**
1. Provjeri da je SQL Server pokrenut
2. Provjeri connection string u appsettings.json
3. Testiraj konekciju:
```bash
sqlcmd -S localhost\SQLEXPRESS -Q "SELECT 1"
```

### Problem: "Database already exists"

**Rješenje:**
Skriptu `InitializeDatabase.sql` možeš sigurno pokrenuti više puta - ima provjere `IF NOT EXISTS`

### Problem: "Port 5201/7223 is already in use"

**Rješenje:**
```bash
# Koristi drugi port
dotnet run --urls "https://localhost:8001;http://localhost:8000"
```

### Problem: "SSL certificate is not trusted"

**Rješenje:**
```bash
# Za development, prihvati self-signed certificat
dotnet dev-certs https --trust
```

## Razvoj

### Struktura Projekta

```
PartnerManagement/
├── Models/              # Modeli podataka
├── Services/            # Poslovka logika
├── Data/                # Baza podataka
├── Pages/               # Blazor stranice
├── Shared/              # Zajedničke komponente
├── wwwroot/             # Statički resursi (CSS, JS)
└── appsettings.json     # Konfiguracija
```

### Hot Reload

Tijekom razvoja, promjene u .razor datotekama su automatski učitane:

```bash
dotnet watch run
```

### Debugging

Koristi VS Code ili Visual Studio Debug sjednice:
- Postavi breakpoint (F9)
- Pokreni aplikaciju u debug modu (F5)
- Koristi Debug Console za ispis

## Deployment

### Production Build

```bash
dotnet build -c Release
```

### Docker (Opcionalno)

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet build

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/bin/Release/net8.0/publish .
ENTRYPOINT ["dotnet", "PartnerManagement.dll"]
```

## Podrška

Ako naides na problem:
1. Provjeri README.md
2. Provjeri ovaj INSTALLATION.md
3. Provjeri error poruke u terminalu
4. Otvori issue na GitHubu

---

**Zadnja ažurenja**: 2026-06-20
