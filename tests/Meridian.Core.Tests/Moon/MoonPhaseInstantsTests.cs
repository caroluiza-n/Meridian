using Meridian.Core.Moon;

namespace Meridian.Core.Tests.Moon;

public class MoonPhaseInstantsTests
{
    // USNO times are UT rounded to the minute (up to 30 s), and Delta T after 2005 is a prediction
    // (about 5 s high in 2024). 1 minute covers both, as declared in docs/specs/01-moon-phase.md.
    private static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(1);

    [Fact]
    public void At_MeeusExample49a_ReturnsExpectedJde()
    {
        // Meeus, Astronomical Algorithms, 2nd ed., Example 49.a: New Moon of February 1977, k = -283.
        var jde = MoonPhaseInstants.At(-283, MoonPhaseKind.NewMoon);

        Assert.Equal(2443192.65118, jde.Value, 1e-5);
    }

    // Each case asks for the next phase from one day before the USNO instant.
    [Theory]
    [InlineData(MoonPhaseKind.NewMoon, 1977, 2, 18, 3, 37)]      // Meeus Example 49.a; USNO
    [InlineData(MoonPhaseKind.NewMoon, 2000, 1, 6, 18, 14)]      // USNO
    [InlineData(MoonPhaseKind.NewMoon, 2024, 1, 11, 11, 57)]     // USNO
    [InlineData(MoonPhaseKind.FirstQuarter, 2024, 1, 18, 3, 52)] // USNO
    [InlineData(MoonPhaseKind.FullMoon, 2024, 1, 25, 17, 54)]    // USNO
    [InlineData(MoonPhaseKind.LastQuarter, 2024, 2, 2, 23, 18)]  // USNO
    [InlineData(MoonPhaseKind.NewMoon, 2024, 12, 30, 22, 27)]    // USNO, year boundary
    [InlineData(MoonPhaseKind.FullMoon, 2025, 1, 13, 22, 27)]    // USNO, first of the next year
    [InlineData(MoonPhaseKind.NewMoon, 2026, 12, 9, 0, 52)]      // USNO
    [InlineData(MoonPhaseKind.FirstQuarter, 2026, 12, 17, 5, 42)] // USNO
    [InlineData(MoonPhaseKind.FullMoon, 2026, 12, 24, 1, 28)]    // USNO
    public void Next_DayBeforeUsnoPhase_ReturnsUsnoInstant(
        MoonPhaseKind kind, int year, int month, int day, int hour, int minute)
    {
        var expected = new DateTimeOffset(year, month, day, hour, minute, 0, TimeSpan.Zero);

        var actual = MoonPhaseInstants.Next(expected.AddDays(-1), kind);

        Assert.Equal(expected, actual, Tolerance);
    }

    [Fact]
    public void Next_AtExactNewMoonInstant_ReturnsFollowingNewMoon()
    {
        var newMoon = MoonPhaseInstants.Next(new DateTimeOffset(2024, 1, 10, 0, 0, 0, TimeSpan.Zero), MoonPhaseKind.NewMoon);

        var next = MoonPhaseInstants.Next(newMoon, MoonPhaseKind.NewMoon);

        // USNO: 2024-02-09 22:59 UT.
        Assert.Equal(new DateTimeOffset(2024, 2, 9, 22, 59, 0, TimeSpan.Zero), next, Tolerance);
    }

    [Fact]
    public void Previous_AtExactNewMoonInstant_ReturnsThatSameNewMoon()
    {
        var newMoon = MoonPhaseInstants.Next(new DateTimeOffset(2024, 1, 10, 0, 0, 0, TimeSpan.Zero), MoonPhaseKind.NewMoon);

        var previous = MoonPhaseInstants.Previous(newMoon, MoonPhaseKind.NewMoon);

        Assert.Equal(newMoon, previous);
    }

    [Fact]
    public void Previous_YearBoundary_ReturnsNewMoonOfDecember30()
    {
        var previous = MoonPhaseInstants.Previous(new DateTimeOffset(2024, 12, 31, 12, 0, 0, TimeSpan.Zero), MoonPhaseKind.NewMoon);

        // USNO: 2024-12-30 22:27 UT.
        Assert.Equal(new DateTimeOffset(2024, 12, 30, 22, 27, 0, TimeSpan.Zero), previous, Tolerance);
    }
}
