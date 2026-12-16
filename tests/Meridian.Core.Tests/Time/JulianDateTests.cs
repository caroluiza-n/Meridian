using Meridian.Core.Time;

namespace Meridian.Core.Tests.Time;

public class JulianDateTests
{
    // Reference values from the USNO Julian Date converter (aa.usno.navy.mil/api/juliandate),
    // queried on 2026-12-16, and from Meeus, Astronomical Algorithms, 2nd ed., chapter 7.
    private const double JdTolerance = 1e-6; // about 0.09 s, well below any displayed precision

    [Theory]
    [InlineData(2000, 1, 1, 12, 0, 0, 2451545.0)]    // J2000 epoch (IAU)
    [InlineData(1957, 10, 4, 19, 26, 24, 2436116.31)] // Meeus Example 7.a, Sputnik 1 launch
    [InlineData(1987, 6, 19, 12, 0, 0, 2446966.0)]    // Meeus, chapter 7 table
    [InlineData(1900, 1, 1, 0, 0, 0, 2415020.5)]      // USNO
    [InlineData(1600, 12, 31, 0, 0, 0, 2305812.5)]    // Meeus, chapter 7 table (secular leap year)
    public void FromDateTimeOffset_UsnoReferenceInstant_ReturnsExpectedJulianDate(
        int year, int month, int day, int hour, int minute, int second, double expectedJd)
    {
        var instant = new DateTimeOffset(year, month, day, hour, minute, second, TimeSpan.Zero);

        var julianDate = JulianDate.FromDateTimeOffset(instant);

        Assert.Equal(expectedJd, julianDate.Value, JdTolerance);
    }

    [Fact]
    public void FromDateTimeOffset_NonUtcOffset_ConvertsToUtcFirst()
    {
        // 09:00 in UTC-3 is 12:00 UTC, the J2000 epoch.
        var instant = new DateTimeOffset(2000, 1, 1, 9, 0, 0, TimeSpan.FromHours(-3));

        var julianDate = JulianDate.FromDateTimeOffset(instant);

        Assert.Equal(2451545.0, julianDate.Value, JdTolerance);
    }

    [Theory]
    [InlineData(2451545.0, 2000, 1, 1, 12, 0, 0)]
    [InlineData(2436116.31, 1957, 10, 4, 19, 26, 24)]
    [InlineData(2446966.0, 1987, 6, 19, 12, 0, 0)]
    [InlineData(2415020.5, 1900, 1, 1, 0, 0, 0)]
    [InlineData(2305812.5, 1600, 12, 31, 0, 0, 0)]
    public void ToDateTimeOffset_UsnoReferenceJulianDate_ReturnsExpectedUtcInstant(
        double jd, int year, int month, int day, int hour, int minute, int second)
    {
        var expected = new DateTimeOffset(year, month, day, hour, minute, second, TimeSpan.Zero);

        var instant = new JulianDate(jd).ToDateTimeOffset();

        Assert.Equal(TimeSpan.Zero, instant.Offset);
        // A double JD near 2.4 million resolves about 40 microseconds; 1 ms covers rounding.
        Assert.Equal(expected, instant, TimeSpan.FromMilliseconds(1));
    }

    [Theory]
    [InlineData(2024, 2, 29, 23, 59, 59)] // leap day
    [InlineData(2024, 12, 31, 23, 59, 59)] // year boundary
    [InlineData(2026, 12, 16, 6, 30, 15)]
    public void ToDateTimeOffset_AfterFromDateTimeOffset_ReturnsOriginalInstant(
        int year, int month, int day, int hour, int minute, int second)
    {
        var original = new DateTimeOffset(year, month, day, hour, minute, second, TimeSpan.Zero);

        var roundTrip = JulianDate.FromDateTimeOffset(original).ToDateTimeOffset();

        Assert.Equal(original, roundTrip, TimeSpan.FromMilliseconds(1));
    }
}
