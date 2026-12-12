using System.ComponentModel.DataAnnotations;
using WellnessHub.Infrastructure;
using WellnessHub.Models;
using WellnessHub.Services.Events;
using WellnessHub.Services.Reports;
using Xunit;

namespace WellnessHub.Tests;

public class ValidationAndUtilsTests
{
    [Fact]
    public void MustBeTrueAttribute_ValidatesCorrectly()
    {
        var attr = new MustBeTrueAttribute();
        Assert.True(attr.IsValid(true));
        Assert.False(attr.IsValid(false));
        Assert.False(attr.IsValid(null));
    }

    [Fact]
    public void ProfileFormModel_RejectsMacroSumNotEqualTo100()
    {
        var model = new ProfileFormModel
        {
            Name = "Ion",
            ProteinPercent = 50,
            CarbsPercent = 50,
            FatPercent = 50,
            HealthDataConsent = true
        };

        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(model, new ValidationContext(model), results, true);

        Assert.False(valid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ProfileFormModel.ProteinPercent)));
    }

    [Fact]
    public void StreakCalculator_CountsConsecutiveDaysIncludingYesterday()
    {
        var today = new DateOnly(2026, 12, 12);
        var dates = new[] { today.AddDays(-1), today.AddDays(-2), today.AddDays(-3), today.AddDays(-5) };

        Assert.Equal(3, StreakCalculator.Compute(dates, today));
    }

    [Fact]
    public void TextNormalizer_StripsDiacriticsAndCase()
    {
        Assert.Equal("mar", TextNormalizer.Normalize("  Măr "));
        Assert.Equal("piept de pui", TextNormalizer.Normalize("Piept de Pui"));
    }

    [Fact]
    public void ReportBuilder_ProducesHtmlAndPlainText_AndEncodesHtml()
    {
        var builder = new ReportBuilder()
            .Title("Raport Test", "<script>alert(1)</script>")
            .Metrics(("Calorii", "2000 kcal", null))
            .Table(["Aliment", "Gramaj"], [["Măr", "150 g"]]);

        var html = builder.BuildHtml();
        var text = builder.BuildText();

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
        Assert.Contains("2000 kcal", text);
        Assert.Contains("Măr | 150 g", text);
    }
}
