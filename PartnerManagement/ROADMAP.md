# Budući Razvoj i Poboljšanja

## Verzija 2.0 - Planirana Poboljšanja

### Funkcionalnosti

- [ ] **Autentifikacija i Autorizacija**
  - [ ] Login sustav sa email potvrdom
  - [ ] Role-based access control (Admin, User, Viewer)
  - [ ] Two-Factor Authentication (2FA)
  - [ ] Session management

- [ ] **Pretraga i Filtriranje**
  - [ ] Napredna pretraga po više kriterija
  - [ ] Filtriranje po tipu partnera
  - [ ] Filtriranje po datumu kreiranja
  - [ ] Paginacija za velike količine podataka

- [ ] **Izvoz Podataka**
  - [ ] Export u Excel (.xlsx)
  - [ ] Export u PDF
  - [ ] CSV export
  - [ ] Emailiranje izvještaja

- [ ] **Upravljanje Policama**
  - [ ] Editiranje postojećih polica
  - [ ] Brisanje polica
  - [ ] Izvještaj o policama po partneru
  - [ ] Analitika premija

- [ ] **Administracija**
  - [ ] Backup baze podataka
  - [ ] Restore baze podataka
  - [ ] User management
  - [ ] Audit log svih promjena

### Tehnička Poboljšanja

- [ ] **Performanse**
  - [ ] Caching strategija (Redis)
  - [ ] Database query optimization
  - [ ] Lazy loading za velike setove podataka
  - [ ] Compression za API response

- [ ] **Sigurnost**
  - [ ] SQL Injection prevencija (već na Dapperu)
  - [ ] CORS konfiguracija
  - [ ] Rate limiting
  - [ ] Data encryption

- [ ] **Testiranje**
  - [ ] Unit testovi (xUnit)
  - [ ] Integration testovi
  - [ ] UI testovi (Playwright)
  - [ ] Performance testovi

- [ ] **Monitoring i Logging**
  - [ ] Serilog integracija
  - [ ] Application Insights
  - [ ] Error tracking (Sentry)
  - [ ] Performance monitoring

### UI/UX Poboljšanja

- [ ] **Grafički Prikazi**
  - [ ] Grafikoni za statistiku partnera
  - [ ] Dashboard sa KPI-jem
  - [ ] Heatmape aktivnosti

- [ ] **Responzivnost**
  - [ ] Mobile app verzija
  - [ ] Progressive Web App (PWA)
  - [ ] Offline mode

- [ ] **Pristupačnost**
  - [ ] WCAG 2.1 AA compliance
  - [ ] Screen reader podrška
  - [ ] Keyboard navigation

## Verzija 3.0 - Enterprise Značajke

- [ ] Multi-tenancy podrška
- [ ] API (REST, GraphQL)
- [ ] Integracija sa eksternim sustavima
- [ ] Machine Learning za prognoziranje
- [ ] Real-time notifikacije (SignalR)

## Arhitektura za Poboljšanja

### Raslojavanje Koda
```
Presentation Layer (Blazor Components)
    ↓
Service Layer (Business Logic)
    ↓
Data Access Layer (Dapper Repositories)
    ↓
Database Layer (SQL Server)
```

### Potrebni NuGet Paketi za Budućnost

```xml
<PackageReference Include="Serilog" Version="3.0.0" />
<PackageReference Include="Serilog.Sinks.Console" Version="5.0.0" />
<PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
<PackageReference Include="xunit" Version="2.6.0" />
<PackageReference Include="FluentValidation" Version="11.7.0" />
<PackageReference Include="AutoMapper" Version="12.0.1" />
<PackageReference Include="Microsoft.AspNetCore.Identity" Version="8.0.0" />
```

## Kako Pridonijeti

1. Fork repozitorij
2. Kreiraj feature branch (`git checkout -b feature/poboljsanje`)
3. Commit promjene (`git commit -am 'Add improvement'`)
4. Push na branch (`git push origin feature/poboljsanje`)
5. Otvori Pull Request

## Bug Reporting

Ako nađeš bug, otvori issue sa:
- Detaljnim opisom problema
- Steps to reproduce
- Expected vs actual behavior
- Screenshots/logs ako je relevantno

---

**Zadnja ažurenja**: 2026-06-20
