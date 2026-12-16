namespace Meridian.Core.Time;

/// <summary>
/// Delta T: how far Terrestrial Time (TT), the uniform time used by astronomical formulas, runs ahead of
/// Universal Time (UT), the time of ordinary clocks. It grows because the Earth's rotation slows down.
/// </summary>
/// <remarks>
/// Polynomials by Espenak and Meeus, "Five Millennium Canon of Solar Eclipses", as published by NASA in
/// "Polynomial Expressions for Delta T" (eclipse.gsfc.nasa.gov/SEhelp/deltatpoly2004.html).
/// Supported from 1900 to 2150. Values after 2005 are predictions made in 2004: for 2024 they give about 74 s,
/// while the measured value is about 69 s, an error far below the minute precision shown by the app.
/// </remarks>
public static class DeltaT
{
    private const int FirstSupportedYear = 1900;
    private const int LastSupportedYear = 2150;

    /// <summary>Returns Delta T, in seconds, for the month containing <paramref name="instant"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The instant is outside 1900 to 2150.</exception>
    public static double SecondsAt(DateTimeOffset instant)
    {
        var utc = instant.UtcDateTime;
        if (utc.Year < FirstSupportedYear || utc.Year > LastSupportedYear)
        {
            throw new ArgumentOutOfRangeException(
                nameof(instant), instant, $"Delta T is supported from {FirstSupportedYear} to {LastSupportedYear}.");
        }

        // Decimal year for the middle of the month, as defined by NASA.
        double y = utc.Year + (utc.Month - 0.5) / 12;

        if (y < 1920)
        {
            double t = y - 1900;
            return -2.79 + 1.494119 * t - 0.0598939 * t * t + 0.0061966 * Math.Pow(t, 3) - 0.000197 * Math.Pow(t, 4);
        }

        if (y < 1941)
        {
            double t = y - 1920;
            return 21.20 + 0.84493 * t - 0.076100 * t * t + 0.0020936 * Math.Pow(t, 3);
        }

        if (y < 1961)
        {
            double t = y - 1950;
            return 29.07 + 0.407 * t - t * t / 233 + Math.Pow(t, 3) / 2547;
        }

        if (y < 1986)
        {
            double t = y - 1975;
            return 45.45 + 1.067 * t - t * t / 260 - Math.Pow(t, 3) / 718;
        }

        if (y < 2005)
        {
            double t = y - 2000;
            return 63.86 + 0.3345 * t - 0.060374 * t * t + 0.0017275 * Math.Pow(t, 3)
                + 0.000651814 * Math.Pow(t, 4) + 0.00002373599 * Math.Pow(t, 5);
        }

        if (y < 2050)
        {
            double t = y - 2000;
            return 62.92 + 0.32217 * t + 0.005589 * t * t;
        }

        // The last term removes the discontinuity with the previous expression at 2050.
        double u = (y - 1820) / 100;
        return -20 + 32 * u * u - 0.5628 * (2150 - y);
    }
}
