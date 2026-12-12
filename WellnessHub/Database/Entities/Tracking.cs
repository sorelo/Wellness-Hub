using WellnessHub.Database.Enums;

namespace WellnessHub.Database.Entities;

/// <summary>Un aliment consumat intr-o zi (cu gramaj). Valorile sunt "inghetate" la momentul adaugarii.</summary>
public class MealEntry
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public Guid FoodId { get; set; }
    public Food Food { get; set; } = null!;

    public DateOnly Date { get; set; }
    public MealType MealType { get; set; }
    public double Grams { get; set; }
    public double Calories { get; set; }
    public double Protein { get; set; }
    public double Carbs { get; set; }
    public double Fat { get; set; }
    public double Fiber { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>O sesiune de sport efectuata.</summary>
public class ExerciseEntry
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;

    public DateOnly Date { get; set; }
    public int Minutes { get; set; }
    public double CaloriesBurned { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Apa consumata (ml).</summary>
public class WaterEntry
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public DateOnly Date { get; set; }
    public int AmountMl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Cantarire - pentru graficul de evolutie a greutatii.</summary>
public class WeightEntry
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public DateOnly Date { get; set; }
    public double WeightKg { get; set; }
    public double? WaistCm { get; set; }
    public string? Note { get; set; }
}

/// <summary>Jurnal zilnic de stare: somn, dispozitie, stres, energie, pasi.</summary>
public class WellnessEntry
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public DateOnly Date { get; set; }
    public double? SleepHours { get; set; }
    public int? SleepQuality { get; set; }   // 1-5
    public int? Mood { get; set; }           // 1-5
    public int? Stress { get; set; }         // 1-5
    public int? Energy { get; set; }         // 1-5
    public int? Steps { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Notificare in aplicatie (clopotelul din bara de sus).</summary>
public class Notification
{
    public Guid Id { get; set; }
    public Guid ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    /// <summary>Cheie folosita pentru a nu trimite de doua ori aceeasi notificare in aceeasi zi.</summary>
    public string? DedupKey { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
