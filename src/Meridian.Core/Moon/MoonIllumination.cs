using Meridian.Core.Coordinates;
using Meridian.Core.Time;

namespace Meridian.Core.Moon;

/// <summary>Fraction of the Moon's disk lit by the Sun, as seen from the Earth.</summary>
/// <remarks>
/// Meeus, Astronomical Algorithms, 2nd ed., chapter 48, lower-accuracy method (formulas 48.4 and 48.1),
/// with the mean elongation and anomalies of chapter 47. Expected error below 1 percentage point.
/// Supported from 1900 to 2150, the range of <see cref="DeltaT"/>.
/// </remarks>
public static class MoonIllumination
{
    // Julian Date of the J2000.0 epoch, 2000 January 1 at 12:00 TT.
    private const double J2000 = 2451545.0;
    private const double DaysPerJulianCentury = 36525.0;

    /// <summary>Returns the lit fraction of the disk at <paramref name="instant"/>, from 0 (New Moon) to 1 (Full Moon).</summary>
    public static double FractionAt(DateTimeOffset instant)
    {
        // The formulas use Terrestrial Time: add Delta T to the UTC instant.
        var terrestrialTime = instant.AddSeconds(DeltaT.SecondsAt(instant));

        // Julian centuries since J2000.0 (Meeus, formula 22.1).
        double t = (JulianDate.FromDateTimeOffset(terrestrialTime).Value - J2000) / DaysPerJulianCentury;
        double t2 = t * t;
        double t3 = t2 * t;
        double t4 = t3 * t;

        // D: how far the Moon is from the Sun in the sky (mean elongation). M, M': mean anomalies (Meeus, ch. 47).
        double elongationDeg = Degrees.Normalize(297.8501921 + 445267.1114034 * t - 0.0018819 * t2 + t3 / 545868 - t4 / 113065000);
        double sunAnomalyDeg = Degrees.Normalize(357.5291092 + 35999.0502909 * t - 0.0001536 * t2 + t3 / 24490000);
        double moonAnomalyDeg = Degrees.Normalize(134.9633964 + 477198.8675055 * t + 0.0087414 * t2 + t3 / 69699 - t4 / 14712000);

        // Phase angle i: the angle Sun-Moon-Earth. 0 degrees at Full Moon, 180 degrees at New Moon (formula 48.4).
        double phaseAngleDeg = 180
            - elongationDeg
            - 6.289 * Degrees.Sin(moonAnomalyDeg)
            + 2.100 * Degrees.Sin(sunAnomalyDeg)
            - 1.274 * Degrees.Sin(2 * elongationDeg - moonAnomalyDeg)
            - 0.658 * Degrees.Sin(2 * elongationDeg)
            - 0.214 * Degrees.Sin(2 * moonAnomalyDeg)
            - 0.110 * Degrees.Sin(elongationDeg);

        // Lit fraction (formula 48.1).
        return (1 + Degrees.Cos(phaseAngleDeg)) / 2;
    }
}
