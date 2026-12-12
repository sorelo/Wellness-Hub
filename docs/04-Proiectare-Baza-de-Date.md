# Etapa I — Proiectarea bazei de date

Baza de date relațională este gestionată prin **Entity Framework Core** (`WellnessDbContext`) cu configurări separate în `Database/EntityConfigurations/Configurations.cs`. În rularea locală implicită utilizează **SQLite**, iar în containerul Docker utilizează **PostgreSQL**.

## 1. Diagrama Entitate-Relație (ER)

```mermaid
erDiagram
    Accounts ||--o{ Profiles : "detine"
    Profiles ||--o{ MealEntries : "inregistreaza"
    Profiles ||--o{ ExerciseEntries : "efectueaza"
    Profiles ||--o{ WaterEntries : "consuma"
    Profiles ||--o{ WeightEntries : "masoara"
    Profiles ||--o{ WellnessEntries : "noteaza"
    Profiles ||--o{ Notifications : "primeste"
    Foods ||--o{ MealEntries : "referit in"
    Exercises ||--o{ ExerciseEntries : "referit in"

    Accounts {
        Guid Id PK
        string Email UK
        string DisplayName
        string PasswordHash
        DateTime CreatedAt
    }

    Profiles {
        Guid Id PK
        Guid AccountId FK
        string Name
        string Email
        DateOnly BirthDate
        string Sex
        double HeightCm
        double WeightKg
        double BodyFatPercent
        string ActivityLevel
        string Goal
        double WeeklyRateKg
        double TargetWeightKg
        string Formula
        int ProteinPercent
        int CarbsPercent
        int FatPercent
        int CustomCalorieTarget
        int CustomWaterTargetMl
        int StepGoal
        bool EmailNotifications
        string AvatarColor
        DateTime CreatedAt
    }

    Foods {
        Guid Id PK
        string Name
        string Category
        double Calories
        double Protein
        double Carbs
        double Fat
        double Fiber
        double ServingGrams
        string ServingName
        Guid CreatedByAccountId
        DateTime CreatedAt
    }

    Exercises {
        Guid Id PK
        string Name
        string Category
        double Met
        Guid CreatedByAccountId
    }

    MealEntries {
        Guid Id PK
        Guid ProfileId FK
        Guid FoodId FK
        DateOnly Date
        string MealType
        double Grams
        double Calories
        double Protein
        double Carbs
        double Fat
        double Fiber
        DateTime CreatedAt
    }

    ExerciseEntries {
        Guid Id PK
        Guid ProfileId FK
        Guid ExerciseId FK
        DateOnly Date
        int Minutes
        double CaloriesBurned
        DateTime CreatedAt
    }

    WaterEntries {
        Guid Id PK
        Guid ProfileId FK
        DateOnly Date
        int AmountMl
        DateTime CreatedAt
    }

    WeightEntries {
        Guid Id PK
        Guid ProfileId FK
        DateOnly Date
        double WeightKg
        double WaistCm
        string Note
    }

    WellnessEntries {
        Guid Id PK
        Guid ProfileId FK
        DateOnly Date
        double SleepHours
        int SleepQuality
        int Mood
        int Stress
        int Energy
        int Steps
        string Notes
    }

    Notifications {
        Guid Id PK
        Guid ProfileId FK
        string Title
        string Message
        string Type
        bool IsRead
        string DedupKey
        DateTime CreatedAt
    }
```

---

## 2. Constrângeri, indecși și reguli de ștergere

- **Account → Profiles (`Cascade`):** ștergerea contului elimină toate profilurile și istoricul acestora.
- **Profile → MealEntries / ExerciseEntries / WaterEntries / WeightEntries / WellnessEntries / Notifications (`Cascade`):** ștergerea unui profil elimină tot jurnalul lui.
- **Food → MealEntries (`Restrict`) & Exercise → ExerciseEntries (`Restrict`):** un aliment sau o activitate referită într-un jurnal nu poate fi ștearsă direct din catalog (integritate referențială).
- **Indecși de performanță și unicitate:**
  - `Accounts(Email)` — **Unique**
  - `Foods(Name)`, `Foods(Category)`
  - `MealEntries(ProfileId, Date)`, `ExerciseEntries(ProfileId, Date)`, `WaterEntries(ProfileId, Date)`
  - `WeightEntries(ProfileId, Date)` — **Unique** (o singură cântărire pe zi per profil, actualizabilă)
  - `WellnessEntries(ProfileId, Date)` — **Unique** (un singur jurnal de stare pe zi per profil)
  - `Notifications(ProfileId, IsRead)`
