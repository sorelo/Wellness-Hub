using WellnessHub.Database.Enums;
using WellnessHub.Services.Calculations;
using Xunit;

namespace WellnessHub.Tests;

public class BmrStrategiesTests
{
    [Fact]
    public void MifflinStJeor_CalculatesCorrectly_ForMaleAndFemale()
    {
        IBmrStrategy strategy = new MifflinStJeorStrategy();

        var male = strategy.Calculate(new BodyMetrics(Sex.Male, 25, 70, 175, null));
        var female = strategy.Calculate(new BodyMetrics(Sex.Female, 25, 60, 165, null));

        // 10*70 + 6.25*175 - 5*25 + 5 = 700 + 1093.75 - 125 + 5 = 1673.75
        Assert.Equal(1673.75, male, 2);
        // 10*60 + 6.25*165 - 5*25 - 161 = 600 + 1031.25 - 125 - 161 = 1345.25
        Assert.Equal(1345.25, female, 2);
    }

    [Fact]
    public void HarrisBenedict_CalculatesCorrectly_ForMaleAndFemale()
    {
        IBmrStrategy strategy = new HarrisBenedictStrategy();

        var male = strategy.Calculate(new BodyMetrics(Sex.Male, 30, 80, 180, null));
        var female = strategy.Calculate(new BodyMetrics(Sex.Female, 30, 65, 165, null));

        Assert.Equal(88.362 + 13.397 * 80 + 4.799 * 180 - 5.677 * 30, male, 2);
        Assert.Equal(447.593 + 9.247 * 65 + 3.098 * 165 - 4.330 * 30, female, 2);
    }

    [Fact]
    public void KatchMcArdle_UsesBodyFat_WhenProvided()
    {
        IBmrStrategy strategy = new KatchMcArdleStrategy();

        // 80 kg with 20% body fat -> 64 kg lean mass -> 370 + 21.6 * 64 = 1752.4
        var bmr = strategy.Calculate(new BodyMetrics(Sex.Male, 28, 80, 180, 20));
        Assert.Equal(1752.4, bmr, 2);
    }

    [Fact]
    public void KatchMcArdle_EstimatesBoerLeanMass_WhenBodyFatMissing()
    {
        IBmrStrategy strategy = new KatchMcArdleStrategy();

        var maleBmr = strategy.Calculate(new BodyMetrics(Sex.Male, 28, 80, 180, null));
        var expectedLean = 0.407 * 80 + 0.267 * 180 - 19.2;
        Assert.Equal(370 + 21.6 * expectedLean, maleBmr, 2);
    }

    [Theory]
    [InlineData(BmrFormula.MifflinStJeor)]
    [InlineData(BmrFormula.HarrisBenedict)]
    [InlineData(BmrFormula.KatchMcArdle)]
    public void AllStrategies_AreLiskovSubstitutable_AndReturnPositiveValues(BmrFormula formula)
    {
        IBmrStrategyFactory factory = new BmrStrategyFactory([
            new MifflinStJeorStrategy(),
            new HarrisBenedictStrategy(),
            new KatchMcArdleStrategy()
        ]);

        var strategy = factory.Get(formula);
        var metrics = new BodyMetrics(Sex.Female, 24, 58, 165, null);

        var result = strategy.Calculate(metrics);
        Assert.True(result is > 900 and < 3000);
        Assert.Equal(formula, strategy.Formula);
    }
}
