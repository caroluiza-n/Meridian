using Meridian.Core.Moon;

namespace Meridian.Core.Tests.Moon;

public class MoonPhaseCalculatorTests
{
    // Reference instants: USNO Moon phase tables (aa.usno.navy.mil/api/moon/phases), queried 2026-12-16.
    private static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(1);
    private static readonly TimeZoneInfo UtcZone = TimeZoneInfo.Utc;
    private static readonly TimeZoneInfo SaoPaulo = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, TimeSpan.Zero);

    [Fact]
    public void Calculate_LeapDay2024_ReturnsNextPhasesAndWaning()
    {
        var info = MoonPhaseCalculator.Calculate(Utc(2024, 2, 29, 12, 0), UtcZone);

        Assert.Equal(Utc(2024, 3, 10, 9, 0), info.NextNewMoon, Tolerance);
        Assert.Equal(Utc(2024, 3, 25, 7, 0), info.NextFullMoon, Tolerance);
        Assert.False(info.IsWaxing); // full Moon was on 2024-02-24
    }

    [Fact]
    public void Calculate_YearBoundary_ReturnsPhasesAcrossYearsAndWaxing()
    {
        var info = MoonPhaseCalculator.Calculate(Utc(2024, 12, 31, 12, 0), UtcZone);

        Assert.Equal(Utc(2024, 12, 30, 22, 27), info.PreviousNewMoon, Tolerance);
        Assert.Equal(Utc(2025, 1, 13, 22, 27), info.NextFullMoon, Tolerance);
        Assert.True(info.IsWaxing);
        Assert.InRange(info.AgeDays, 0.5, 0.6); // about 13.5 hours after the new Moon
    }

    [Fact]
    public void Calculate_AtExactNewMoon_ReturnsDarkMoonAndFollowingNewMoon()
    {
        var newMoon = MoonPhaseInstants.Next(Utc(2024, 1, 10, 0, 0), MoonPhaseKind.NewMoon);

        var info = MoonPhaseCalculator.Calculate(newMoon, UtcZone);

        Assert.True(info.IlluminatedFraction < 0.01);
        Assert.Equal(0, info.AgeDays, 1e-6);
        Assert.Equal(Utc(2024, 2, 9, 22, 59), info.NextNewMoon, Tolerance);
        Assert.True(info.IsWaxing);
    }

    [Fact]
    public void Calculate_AtExactFullMoon_ReturnsFullyLitAndNoLongerWaxing()
    {
        var fullMoon = MoonPhaseInstants.Next(Utc(2024, 1, 24, 0, 0), MoonPhaseKind.FullMoon);

        var info = MoonPhaseCalculator.Calculate(fullMoon, UtcZone);

        Assert.True(info.IlluminatedFraction > 0.99);
        Assert.False(info.IsWaxing);
    }

    [Theory]
    [InlineData(MoonPhaseKind.FirstQuarter)]
    [InlineData(MoonPhaseKind.LastQuarter)]
    public void Calculate_AtExactQuarter_ReturnsAboutHalfLit(MoonPhaseKind quarter)
    {
        var instant = MoonPhaseInstants.Next(Utc(2024, 1, 12, 0, 0), quarter);

        var info = MoonPhaseCalculator.Calculate(instant, UtcZone);

        Assert.InRange(info.IlluminatedFraction, 0.45, 0.55);
    }

    [Theory]
    [InlineData(2024, 1, 25, 8, 0, "UTC", MoonPhaseName.FullMoon)]
    [InlineData(2024, 1, 18, 20, 0, "UTC", MoonPhaseName.FirstQuarter)]
    [InlineData(2024, 1, 20, 12, 0, "UTC", MoonPhaseName.WaxingGibbous)]
    [InlineData(2024, 1, 14, 12, 0, "UTC", MoonPhaseName.WaxingCrescent)]
    [InlineData(2024, 1, 29, 12, 0, "UTC", MoonPhaseName.WaningGibbous)]
    [InlineData(2024, 2, 6, 12, 0, "UTC", MoonPhaseName.WaningCrescent)]
    // Full Moon 2026-12-24 01:28 UTC is 2026-12-23 22:28 in Sao Paulo (UTC-3).
    [InlineData(2026, 12, 23, 23, 0, "America/Sao_Paulo", MoonPhaseName.FullMoon)]
    [InlineData(2026, 12, 23, 23, 0, "UTC", MoonPhaseName.WaxingGibbous)]
    [InlineData(2026, 12, 24, 12, 0, "America/Sao_Paulo", MoonPhaseName.WaningGibbous)]
    [InlineData(2026, 12, 24, 12, 0, "UTC", MoonPhaseName.FullMoon)]
    public void Calculate_SpecPhaseNameCase_ReturnsExpectedName(
        int year, int month, int day, int hour, int minute, string timeZoneId, MoonPhaseName expected)
    {
        var timeZone = timeZoneId == "UTC" ? UtcZone : SaoPaulo;

        var info = MoonPhaseCalculator.Calculate(Utc(year, month, day, hour, minute), timeZone);

        Assert.Equal(expected, info.Phase);
    }

    [Fact]
    public void Calculate_NonUtcOffset_ReturnsInstantInUtc()
    {
        var instant = new DateTimeOffset(2024, 1, 20, 9, 0, 0, TimeSpan.FromHours(-3));

        var info = MoonPhaseCalculator.Calculate(instant, SaoPaulo);

        Assert.Equal(TimeSpan.Zero, info.Instant.Offset);
        Assert.Equal(TimeSpan.Zero, info.NextFullMoon.Offset);
        Assert.Equal(instant, info.Instant);
    }
}
