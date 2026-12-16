using Meridian.Core.Time;

namespace Meridian.Core.Tests.Time;

public class DeltaTTests
{
    // Observed Delta T values from NASA, "Delta T and Universal Time" (eclipse.gsfc.nasa.gov/SEhelp/deltaT.html),
    // queried on 2026-12-16. The values are for the start of each year; the polynomials evaluate mid-January,
    // and they are themselves fits, so 1 second is the tolerance.
    private const double ToleranceSeconds = 1.0;

    [Theory]
    [InlineData(1970, 40.18)]
    [InlineData(1975, 45.48)]
    [InlineData(1980, 50.54)]
    [InlineData(1990, 56.86)]
    [InlineData(2000, 63.83)]
    [InlineData(2005, 64.69)]
    public void SecondsAt_NasaObservedYear_ReturnsObservedValue(int year, double expectedSeconds)
    {
        var instant = new DateTimeOffset(year, 1, 15, 0, 0, 0, TimeSpan.Zero);

        double seconds = DeltaT.SecondsAt(instant);

        Assert.Equal(expectedSeconds, seconds, ToleranceSeconds);
    }

    [Theory]
    [InlineData(1920)]
    [InlineData(1941)]
    [InlineData(1961)]
    [InlineData(1986)]
    [InlineData(2005)]
    [InlineData(2050)] // NASA added a term to the 2050-2150 expression to remove this discontinuity
    public void SecondsAt_AcrossPolynomialBoundary_ChangesSmoothly(int boundaryYear)
    {
        var before = new DateTimeOffset(boundaryYear - 1, 12, 15, 0, 0, 0, TimeSpan.Zero);
        var after = new DateTimeOffset(boundaryYear, 1, 15, 0, 0, 0, TimeSpan.Zero);

        double jumpSeconds = Math.Abs(DeltaT.SecondsAt(after) - DeltaT.SecondsAt(before));

        // Delta T changes by at most about 1.5 s per year in this period, so one month moves it well under 1 s.
        Assert.True(jumpSeconds < 1.0, $"Delta T jumped {jumpSeconds:F2} s at {boundaryYear}.");
    }

    [Theory]
    [InlineData(1899)]
    [InlineData(2151)]
    public void SecondsAt_OutsideSupportedRange_Throws(int year)
    {
        var instant = new DateTimeOffset(year, 6, 1, 0, 0, 0, TimeSpan.Zero);

        Assert.Throws<ArgumentOutOfRangeException>(() => DeltaT.SecondsAt(instant));
    }
}
