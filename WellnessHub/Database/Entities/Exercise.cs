namespace WellnessHub.Database.Entities;

/// <summary>
/// Activitate sportiva din catalog. In loc de "kcal pe ora" fix (ca in Java), folosim valoarea MET
/// (Metabolic Equivalent of Task): kcal = MET x greutate(kg) x durata(ore) - mult mai exact.
/// </summary>
public class Exercise
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Category { get; set; } = "Cardio";
    public double Met { get; set; }
    public Guid? CreatedByAccountId { get; set; }
    public bool IsCustom => CreatedByAccountId.HasValue;
}
