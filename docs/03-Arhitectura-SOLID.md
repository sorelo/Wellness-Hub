# Etapa I — Arhitectura aplicației și Principiile SOLID

## 1. Arhitectura pe straturi (MVC + Services + Repositories)

Aplicația respectă separarea strictă a responsabilităților: controlerele primesc cererile HTTP și returnează View-uri sau JSON fără a accesa baza de date, serviciile conțin logica de business și mapează entitățile în DTO-uri, iar repository-urile încapsulează interogările Entity Framework Core.

```mermaid
flowchart TB
    subgraph UI["Prezentare (Views + Controllers subțiri)"]
        V["Razor Views / Chart.js / Bootstrap 5"]
        C["Controllers (Account, Profile, Home, Diary, Catalog, Progress, Statistics, Reports, Legal)"]
        DTO["Models &amp; DTOs (ProfileDto, FoodDto, MealEntryDto, ...)"]
    end

    subgraph BLL["Business Logic (Services)"]
        SI["Interfețe segregate ISP (IProfileQueryService, IMealLogService, INotificationReader, ...)"]
        S["Servicii (ProfileService, FoodService, DiaryService, StatisticsService, ReportService)"]
        CALC["Calcule &amp; Strategii (NutritionCalculator, IBmrStrategy, IBmrStrategyFactory)"]
        OBS["Evenimente Observer (IWellnessEventPublisher, CalorieGoalObserver, StreakObserver, ...)"]
        MAIL["Livrare Email LSP (BaseEmailService -> SmtpEmailService / LocalFileEmailService)"]
    end

    subgraph DAL["Acces la date (Repositories + EF Core)"]
        RI["Interfețe Repository (IAccountRepository, IProfileRepository, IFoodRepository, ...)"]
        R["Implementări EF Core (AccountRepository, ProfileRepository, ...)"]
        DB["WellnessDbContext + IDatabaseProviderFactory"]
        SQL[("SQLite (local) / PostgreSQL (Docker)")]
    end

    V --> C
    C --> DTO
    C --> SI
    SI -.-> S
    S --> CALC
    S --> OBS
    OBS --> MAIL
    S --> RI
    OBS --> RI
    RI -.-> R
    R --> DB
    DB --> SQL
```

---

## 2. Respectarea principiilor SOLID

| Principiu | Modul de aplicare în Wellness Hub | Exemple concrete din cod |
|---|---|---|
| **S — Single Responsibility (SRP)** | Fiecare strat are o singură responsabilitate: controlerele doar orchestrează HTTP (`1` apel de serviciu per acțiune, fără `WellnessDbContext`), serviciile implementează logica de business, repository-urile execută accesul la date, iar `EntityMappers` și `Models/Dtos` separă complet entitățile EF Core de modelele pentru UI. | `DiaryController`, `ProfileController`, `EntityMappers.cs`, `EntityDtos.cs`, `AccountRepository.cs` |
| **O — Open/Closed (OCP)** | Calculul BMR și reacțiile la evenimente pot fi extinse prin adăugarea unei noi strategii sau a unui nou observator și înregistrarea în containerul DI, fără a modifica `NutritionCalculator` sau `DiaryService`. | `IBmrStrategy` (`MifflinStJeorStrategy`, `HarrisBenedictStrategy`, `KatchMcArdleStrategy`), `IWellnessEventObserver` |
| **L — Liskov Substitution (LSP)** | Toate implementările `IBmrStrategy` sunt complet independente și substituibile fără excepții sau dependențe între ele (`KatchMcArdleStrategy` folosește formula Boer când procentul de grăsime lipsește). Similar, `SmtpEmailService` și `LocalFileEmailService` derivă din `BaseEmailService : IEmailService` și sunt perfect interschimbabile prin DI. | `BmrStrategies.cs`, `EmailServices.cs` (`BaseEmailService`) |
| **I — Interface Segregation (ISP)** | Interfețele sunt granulare, separate pe nevoile clienților (Command/Query și pe domeniu): controlerele și serviciile nu depind de metode pe care nu le folosesc (ex. `_Layout.cshtml` injectează doar `IProfileQueryService` și `INotificationReader`, iar observatorii doar `INotificationWriter`). | `Services/Abstractions/*.cs` (20 de interfețe dedicate), `Repositories/Abstractions/*.cs` (10 interfețe) |
| **D — Dependency Inversion (DIP)** | Modulele de nivel înalt (controlere, servicii, observatori) depind exclusiv de abstracții injectate prin constructor cu mecanismul nativ ASP.NET Core DI (`Program.cs`), ceea ce permite și testarea unitară cu repository-uri fake în memorie. | `Program.cs`, `ServicesCrudTests.cs` |

---

## 3. Design Patterns utilizate

- **Repository Pattern:** `Repositories/Abstractions/*` și `Repositories/Implementations/*` decuplează serviciile de EF Core.
- **Factory Pattern:** `DatabaseProviderFactory : IDatabaseProviderFactory` (alege între `Sqlite` și `Postgres`) și `BmrStrategyFactory : IBmrStrategyFactory` (rezolvă strategia BMR).
- **Strategy Pattern:** `IBmrStrategy` pentru formulele metabolice (Mifflin-St Jeor, Harris-Benedict, Katch-McArdle).
- **Observer Pattern:** `IWellnessEventPublisher` și cei 5 observatori (`CalorieGoalObserver`, `WaterGoalObserver`, `ActivityObserver`, `WeightGoalObserver`, `StreakObserver`).
- **Builder Pattern:** `ReportBuilder` construiește fluent rapoartele cu două reprezentări (HTML și Text simplu).
- **Template Method Pattern:** `BaseEmailService` definește fluxul comun de construire și trimitere a mesajelor, lăsând configurarea transportului subclaselor `SmtpEmailService` și `LocalFileEmailService`.
