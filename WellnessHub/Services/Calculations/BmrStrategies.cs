using WellnessHub.Database.Enums;

namespace WellnessHub.Services.Calculations;

/// <summary>Datele corporale necesare formulelor metabolice.</summary>
public record BodyMetrics(Sex Sex, int Age, double WeightKg, double HeightCm, double? BodyFatPercent);

/// <summary>Strategie de calcul a ratei metabolice bazale (Strategy Pattern).</summary>
public interface IBmrStrategy
{
    BmrFormula Formula { get; }
    double Calculate(BodyMetrics metrics);
}

public interface IBmrStrategyFactory
{
    IBmrStrategy Get(BmrFormula formula);
}

/// <summary>Formula Mifflin-St Jeor (1990).</summary>
public class MifflinStJeorStrategy : IBmrStrategy
{
    public BmrFormula Formula => BmrFormula.MifflinStJeor;

    public double Calculate(BodyMetrics m)
    {
        var bmr = 10 * m.WeightKg + 6.25 * m.HeightCm - 5 * m.Age;
        return m.Sex == Sex.Male ? bmr + 5 : bmr - 161;
    }
}

/// <summary>Formula Harris-Benedict revizuită (Roza &amp; Shizgal, 1984).</summary>
public class HarrisBenedictStrategy : IBmrStrategy
{
    public BmrFormula Formula => BmrFormula.HarrisBenedict;

    public double Calculate(BodyMetrics m) => m.Sex == Sex.Male
        ? 88.362 + 13.397 * m.WeightKg + 4.799 * m.HeightCm - 5.677 * m.Age
        : 447.593 + 9.247 * m.WeightKg + 3.098 * m.HeightCm - 4.330 * m.Age;
}

/// <summary>
/// Formula Katch-McArdle bazată pe masa slabă (LBM).
/// Dacă procentul de grăsime lipsește, estimează masa slabă prin formula Boer.
/// </summary>
public class KatchMcArdleStrategy : IBmrStrategy
{
    public BmrFormula Formula => BmrFormula.KatchMcArdle;

    public double Calculate(BodyMetrics m)
    {
        double leanMass;
        if (m.BodyFatPercent is { } bf and > 0 and < 70)
        {
            leanMass = m.WeightKg * (1 - bf / 100.0);
        }
        else
        {
            var boer = m.Sex == Sex.Male
                ? 0.407 * m.WeightKg + 0.267 * m.HeightCm - 19.2
                : 0.252 * m.WeightKg + 0.473 * m.HeightCm - 48.3;
            leanMass = Math.Max(20.0, boer);
        }
        return 370 + 21.6 * leanMass;
    }
}

/// <summary>Factory care selectează strategia BMR din implementările înregistrate prin DI.</summary>
public class BmrStrategyFactory(IEnumerable<IBmrStrategy> strategies) : IBmrStrategyFactory
{
    private readonly Dictionary<BmrFormula, IBmrStrategy> _strategies = strategies.ToDictionary(s => s.Formula);

    public IBmrStrategy Get(BmrFormula formula) =>
        _strategies.TryGetValue(formula, out var strategy) ? strategy : _strategies[BmrFormula.MifflinStJeor];
}
