# Wellness Hub — Proiect IS2 (Serviciu WEB)

Aplicație web **ASP.NET Core MVC (.NET 10)** pentru monitorizarea nutriției, activității fizice, hidratării, greutății și stării de bine, proiectată conform principiilor **SOLID** și containerizată cu **Docker**.

- **Echipa:** Ilie Marian-Ionut, Debruyker Ioana-Beatrice (Grupa **643AB**)
- **Coordonator:** Bogdan MOCANU · **Responsabili temă:** Bogdan MOCANU, Silviu Pantelimon

---

## Documentație Etapa I (Proiectare)

- [01 — Echipa și User Stories](docs/01-Echipa-si-User-Stories.md)
- [02 — Product Backlog](docs/02-Backlog.md)
- [03 — Arhitectura aplicației și Principiile SOLID](docs/03-Arhitectura-SOLID.md)
- [04 — Proiectarea bazei de date (ER)](docs/04-Proiectare-Baza-de-Date.md)

---

## Rulare locală rapidă (SQLite)

Pornește cu **`run.bat`** sau din terminal:

```powershell
dotnet run --project WellnessHub/WellnessHub.csproj --launch-profile http
```

Aplicația rulează pe **`http://localhost:5150`**. La prima pornire, baza de date locală (`WellnessHub/App_Data/wellnesshub.db`) este creată și populată automat cu alimentele din `SeedData/foods.csv`, exercițiile din `SeedData/exercises.csv` și contul demonstrativ **`demo@wellnesshub.ro`** / **`Demo123!`**.

---

## Rulare cu Docker Compose (PostgreSQL + Web)

Sunt incluse fișierele `WellnessHub/Dockerfile`, `.dockerignore`, `deploy/docker-compose.yml` și scripturile din `scripts/` (`.ps1`, `.sh`, plus `docker-up.bat` / `docker-down.bat` în rădăcină):

```powershell
# Pornire containere (PostgreSQL 17 + Wellness Hub pe portul 8080)
.\scripts\docker-up.ps1

# Oprire containere (-CleanVolumes pentru a șterge și volumul de date)
.\scripts\docker-down.ps1

# Vizualizare loguri
.\scripts\docker-logs.ps1
```

În Linux / macOS / Git Bash sunt disponibile echivalentele `scripts/docker-build.sh`, `scripts/docker-up.sh`, `scripts/docker-down.sh`, `scripts/docker-logs.sh`. După pornire, aplicația este accesibilă la **`http://localhost:8080`**.

---

## Teste unitare (xUnit)

```powershell
dotnet test WellnessHub.slnx
```

Suita `WellnessHub.Tests` verifică strategiile BMR (Mifflin-St Jeor, Harris-Benedict, Katch-McArdle și substituibilitatea LSP), `NutritionCalculator`, validările (`MustBeTrueAttribute`, suma macronutrienților), `ReportBuilder`, `StreakCalculator` și operațiile CRUD ale serviciilor cu repository-uri fake în memorie.

---

## Structura proiectului

- `WellnessHub/Controllers/` — controlere subțiri (`Account`, `Profile`, `Home`, `Diary`, `Catalog`, `Progress`, `Statistics`, `Reports`, `Legal`)
- `WellnessHub/Models/` & `Models/Dtos/` — ViewModels și DTO-uri (fără entități EF Core expuse în UI)
- `WellnessHub/Database/` — `WellnessDbContext`, entități, configurări Fluent API și `DatabaseSeeder`
- `WellnessHub/Repositories/` — interfețe granulare și implementări EF Core
- `WellnessHub/Services/` — interfețe segregate ISP, servicii, mappere, strategii BMR, observatori și `ReportBuilder`
- `WellnessHub.Tests/` — teste unitare xUnit
- `deploy/` & `scripts/` — configurație Docker Compose și scripturi de automatizare
- `docs/` — documentația de proiectare (Etapa I)
