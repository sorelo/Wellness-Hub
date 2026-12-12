namespace WellnessHub.Database.Entities;

/// <summary>
/// Aliment din catalog (echivalentul "Catalog.alimente" din Java, dar cu macronutrienti).
/// Toate valorile sunt raportate la 100g, ca in aplicatiile din industrie.
/// </summary>
public class Food
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Category { get; set; } = "Altele";
    public double Calories { get; set; }
    public double Protein { get; set; }
    public double Carbs { get; set; }
    public double Fat { get; set; }
    public double Fiber { get; set; }
    /// <summary>Portia uzuala in grame (ex: 1 ou = 50g) - pentru adaugare rapida.</summary>
    public double? ServingGrams { get; set; }
    public string? ServingName { get; set; }

    /// <summary>Alimentele adaugate de utilizator; null = aliment din catalogul global.</summary>
    public Guid? CreatedByAccountId { get; set; }
    public bool IsCustom => CreatedByAccountId.HasValue;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
