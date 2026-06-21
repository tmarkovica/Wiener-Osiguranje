# Partner Management - Insurance Company

## Project Description

Web application for managing insurance company partners, developed in C# with Blazor technology. The application enables adding, viewing, and managing partners and their policies.

## Tehnologije

- **Backend**: C# (.NET 8.0)
- **Frontend**: Blazor WebAssembly
- **Baza podataka**: SQL Server
- **ORM**: Dapper
- **UI**: Bootstrap 4

## Karakteristike

### Tri glavne stranice:

1. **Lista Partnera** (/)
   - Prikaz svih partnera sortiranog po datumu od najnovijeg
   - Skraćeni prikaz podataka (bez adrese i email-a kreatora)
   - Mogućnost klika na redak za detaljni pregled
   - Označavanje sa ⭐ partnera s više od 5 polica ili iznosom većim od 5000 kn
   - Mogućnost dodavanja polica za svakog partnera
   - Gumb za dodavanje novog partnera

2. **Dodaj Partnera** (/add-partner)
   - Forma za unos svih podataka partnera
   - Validacija u realnom vremenu sa detaljnim povratnim informacijama
   - Validacija jedinstvenog broja partnera (20 znamenki)
   - Validacija jedinstvenog vanjskog koda (10-20 znakova)
   - Validacija Hrvatske OIB (11 znamenki) - opcionalno
   - Validacija email adrese
   - Nakon uspješnog unosa, automatski preusmjeravanje na listu s vizualnim isticanjem novog partnera

3. **Upravljanje Policama**
   - Dodavanje polica za odabranog partnera
   - Prikaz svih polica u modalnom prozoru detalja
   - Validacija broja police (10-15 znakova)
   - Validacija iznosa police

## Zahtjevi za Podatke

### Partner
- **FirstName** (obavezno): 2-255 znakova
- **LastName** (obavezno): 2-255 znakova
- **Address** (opcionalno): Alfanumerik
- **PartnerNumber** (obavezno): Točno 20 znamenki
- **CroatianPIN** (opcionalno): 11 znamenki
- **PartnerTypeId** (obavezno): 1 (Fizička osoba) ili 2 (Pravna osoba)
- **Gender** (obavezno): M (Muški), F (Ženski), N (Nedefinirano)
- **IsForeign** (obavezno): Boolean
- **ExternalCode** (obavezno): 10-20 znakova, jedinstven
- **CreatedByUser** (obavezno): Email adresa
- **CreatedAtUtc** (obavezno): Automatski postavljeni UTC datum

### Polica
- **PolicyNumber** (obavezno): 10-15 znakova
- **Amount** (obavezno): Dekadna vrijednost

## Postavljanje

### Preduvjeti
- .NET 8.0 SDK
- SQL Server ili SQL Server Express
- Visual Studio Code ili Visual Studio

### Instalacija

1. **Kloniraj repozitorij**
   ```bash
   git clone https://github.com/vase-username/wiener.git
   cd wiener/PartnerManagement
   ```

2. **Inicijaliziraj bazu podataka**
   - Otvori `Data/InitializeDatabase.sql` u SQL Server Management Studio
   - Izvrši skriptu za kreiranje baze i tablica
   - Ili koristi EntityFramework migracije (ako su postavljene)

3. **Ažuriraj connection string** (ako je potrebno)
   - Otvori `appsettings.json`
   - Ažuriraj `ConnectionStrings.DefaultConnection` prema tvojoj SQL Server instanci

4. **Instaliraj NuGet pakete**
   ```bash
   dotnet restore
   ```

5. **Izgradi projekt**
   ```bash
   dotnet build
   ```

6. **Pokreni aplikaciju**
   ```bash
   dotnet run
   ```

   Aplikacija će biti dostupna na `https://localhost:5001`

## Struktura Projekta

```
PartnerManagement/
├── Models/
│   ├── Partner.cs              # Model podataka za partnera
│   ├── ValidationResult.cs     # Model za rezultate validacije
│
├── Data/
│   ├── DatabaseService.cs      # Servis za konekciju na bazu
│   └── InitializeDatabase.sql  # SQL skripte za inicijalizaciju
│
├── Services/
│   ├── PartnerService.cs       # CRUD operacije za partnere
│   ├── PolicyService.cs        # CRUD operacije za police
│   └── ValidatorService.cs     # Validacija podataka
│
├── Pages/
│   ├── Index.razor             # Glavna stranica (lista partnera)
│   └── AddPartner.razor        # Forma za dodavanje partnera
│
├── Shared/
│   └── MainLayout.razor        # Glavni layout aplikacije
│
├── wwwroot/
│   ├── index.html              # HTML glavna datoteka
│   └── app.css                 # CSS stilovi
│
├── App.razor                   # Blazor aplikacijska komponenta
├── Program.cs                  # Konfiguracija aplikacije
├── appsettings.json            # Konfiguracija
└── PartnerManagement.csproj    # Projektna datoteka
```

## Validacija

Aplikacija provodi sljedeće validacije:

- **Imena i prezimena**: Između 2 i 255 znakova
- **Broj partnera**: Točno 20 znamenki
- **Vanjski kod**: Između 10 i 20 znakova, jedinstven
- **Email**: Validan format email adrese
- **Hrvatski OIB**: 11 znamenki (opcionalno)
- **Tip partnera**: Samo 1 ili 2
- **Spol**: Samo M, F, N
- **Polica - broj**: Između 10 i 15 znakova
- **Polica - iznos**: Veći od 0

## Kvaliteta Isporuke

Ova isporuka sadrži:

✅ **Kompletan kod** - Sve tri stranice u potpunosti implementirane  
✅ **Validacija** - Sveobuhvatna validacija na strani servera i klijenta  
✅ **Baza podataka** - SQL Server s indeksima za performanse  
✅ **UI/UX** - Bootstrap 4 responzivni dizajn  
✅ **Greške** - Detaljne poruke o greškama  
✅ **Sigurnost** - Sprječavanje dupliciranih vanjskih kodova  
✅ **Git** - Verzioniranje koda sa Gitom  

### Mogućnosti za Poboljšanja (za buduće verzije)

- Dodavanje autentifikacije i autorizacije
- Eksportovanje podataka u Excel/PDF
- Filtriranje i pretragu po različitim poljima
- Paginacija za veće količine podataka
- Testovi (Unit i Integration testovi)
- Caching za poboljšane performanse
- Audit log za sve promjene
- Two-Factor Authentication

## GitHub Isporuka

Projekt je dostupan na GitHubu sa sljedećim:

```bash
# Kloniraj repozitorij
git clone https://github.com/vase-username/wiener.git

# Pregled verzija
git tag
# Output: isporuka-v1

# Pregled commitima
git log --oneline
```

## Autor

Razvojni tim - Osiguravajuće Društvo

## Licence

MIT License

## Kontakt i Podrška

Za pitanja ili problem kontaktiraj dev-team@insurance-company.com

---

**Napomena**: Ovo je finalna isporuka verzije 1.0 - "isporuka-v1"
