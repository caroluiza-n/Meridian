using Meridian.Core.Coordinates;
using Meridian.Core.Time;

namespace Meridian.Core.Moon;

/// <summary>
/// Instants of the principal Moon phases (New Moon, quarters, Full Moon).
/// </summary>
/// <remarks>
/// Meeus, Astronomical Algorithms, 2nd ed., chapter 49. The algorithm starts from the mean phase
/// (a steady 29.53-day rhythm) and adds periodic corrections for the elliptical, Sun-perturbed lunar orbit.
/// The algorithm gives Terrestrial Time; <see cref="Next"/> and <see cref="Previous"/> convert it to UTC with
/// <see cref="DeltaT"/>, so they support 1900 to 2150. Expected error below 1 minute in that range.
/// </remarks>
public static class MoonPhaseInstants
{
    // Mean length of a lunation, New Moon to New Moon (Meeus, ch. 49, formula 49.1).
    private const double SynodicMonthDays = 29.530588861;

    // JDE of the mean New Moon of 2000 January 6, where k = 0 (Meeus, ch. 49, formula 49.1).
    private const double MeanNewMoonEpochJde = 2451550.09766;

    /// <summary>Returns the first instant of the given phase strictly after <paramref name="instant"/>, in UTC.</summary>
    public static DateTimeOffset Next(DateTimeOffset instant, MoonPhaseKind kind)
    {
        // Start one lunation early: the true phase can differ from the mean one by more than half a day.
        int lunation = ApproximateLunation(instant) - 1;

        while (true)
        {
            var candidate = UtcAt(lunation, kind);
            if (candidate > instant)
            {
                return candidate;
            }

            lunation++;
        }
    }

    /// <summary>Returns the last instant of the given phase at or before <paramref name="instant"/>, in UTC.</summary>
    public static DateTimeOffset Previous(DateTimeOffset instant, MoonPhaseKind kind)
    {
        int lunation = ApproximateLunation(instant) + 1;

        while (true)
        {
            var candidate = UtcAt(lunation, kind);
            if (candidate <= instant)
            {
                return candidate;
            }

            lunation--;
        }
    }

    // The phase instant in UTC: Terrestrial Time from Meeus minus Delta T.
    private static DateTimeOffset UtcAt(int lunation, MoonPhaseKind kind)
    {
        var terrestrialTime = At(lunation, kind).ToDateTimeOffset();
        return terrestrialTime.AddSeconds(-DeltaT.SecondsAt(terrestrialTime));
    }

    /// <summary>
    /// Returns the Julian Ephemeris Day of a phase in a given lunation.
    /// </summary>
    /// <param name="lunation">Lunations counted from the New Moon of 2000 January 6 (0); negative before it.</param>
    /// <param name="kind">The phase within that lunation.</param>
    /// <remarks>Meeus, chapter 49. Meeus calls the lunation plus the phase fraction (.0, .25, .5, .75) "k".</remarks>
    public static JulianDate At(int lunation, MoonPhaseKind kind)
    {
        double k = lunation + PhaseOffset(kind);

        // Time in Julian centuries from J2000.0 (formula 49.3).
        double t = k / 1236.85;
        double t2 = t * t;
        double t3 = t2 * t;
        double t4 = t3 * t;

        // Mean phase (formula 49.1).
        double jde = MeanNewMoonEpochJde
            + SynodicMonthDays * k
            + 0.00015437 * t2
            - 0.000000150 * t3
            + 0.00000000073 * t4;

        // Eccentricity of the Earth's orbit factor (formula 47.6).
        double e = 1 - 0.002516 * t - 0.0000074 * t2;

        var arguments = new PhaseArguments(
            SunAnomalyDeg: Degrees.Normalize(2.5534 + 29.10535670 * k - 0.0000014 * t2 - 0.00000011 * t3),
            MoonAnomalyDeg: Degrees.Normalize(201.5643 + 385.81693528 * k + 0.0107582 * t2 + 0.00001238 * t3 - 0.000000058 * t4),
            MoonLatitudeArgumentDeg: Degrees.Normalize(160.7108 + 390.67050284 * k - 0.0016118 * t2 - 0.00000227 * t3 + 0.000000011 * t4),
            AscendingNodeDeg: Degrees.Normalize(124.7746 - 1.56375588 * k + 0.0020672 * t2 + 0.00000215 * t3));

        var terms = kind switch
        {
            MoonPhaseKind.NewMoon => NewMoonTerms,
            MoonPhaseKind.FullMoon => FullMoonTerms,
            _ => QuarterTerms,
        };

        jde += SumTerms(terms, arguments, e);

        if (kind == MoonPhaseKind.FirstQuarter)
        {
            jde += QuarterCorrection(arguments, e);
        }
        else if (kind == MoonPhaseKind.LastQuarter)
        {
            jde -= QuarterCorrection(arguments, e);
        }

        jde += PlanetaryCorrection(k, t2);

        return new JulianDate(jde);
    }

    private static int ApproximateLunation(DateTimeOffset instant)
    {
        double jd = JulianDate.FromDateTimeOffset(instant).Value;
        return (int)Math.Floor((jd - MeanNewMoonEpochJde) / SynodicMonthDays);
    }

    private static double PhaseOffset(MoonPhaseKind kind) => kind switch
    {
        MoonPhaseKind.NewMoon => 0.0,
        MoonPhaseKind.FirstQuarter => 0.25,
        MoonPhaseKind.FullMoon => 0.5,
        MoonPhaseKind.LastQuarter => 0.75,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    private static double SumTerms(PhaseTerm[] terms, PhaseArguments arguments, double e)
    {
        double sum = 0;
        foreach (var term in terms)
        {
            double argumentDeg = term.SunAnomaly * arguments.SunAnomalyDeg
                + term.MoonAnomaly * arguments.MoonAnomalyDeg
                + term.MoonLatitudeArgument * arguments.MoonLatitudeArgumentDeg
                + term.AscendingNode * arguments.AscendingNodeDeg;

            sum += term.Coefficient * Math.Pow(e, term.EccentricityPower) * Degrees.Sin(argumentDeg);
        }

        return sum;
    }

    // Extra correction W, added for First Quarter and subtracted for Last Quarter (Meeus, ch. 49).
    private static double QuarterCorrection(PhaseArguments a, double e) =>
        0.00306
        - 0.00038 * e * Degrees.Cos(a.SunAnomalyDeg)
        + 0.00026 * Degrees.Cos(a.MoonAnomalyDeg)
        - 0.00002 * Degrees.Cos(a.MoonAnomalyDeg - a.SunAnomalyDeg)
        + 0.00002 * Degrees.Cos(a.MoonAnomalyDeg + a.SunAnomalyDeg)
        + 0.00002 * Degrees.Cos(2 * a.MoonLatitudeArgumentDeg);

    // Additional corrections for all phases, caused mainly by the planets (Meeus, ch. 49, arguments A1 to A14).
    private static double PlanetaryCorrection(double k, double t2) =>
        0.000325 * Degrees.Sin(299.77 + 0.107408 * k - 0.009173 * t2)
        + 0.000165 * Degrees.Sin(251.88 + 0.016321 * k)
        + 0.000164 * Degrees.Sin(251.83 + 26.651886 * k)
        + 0.000126 * Degrees.Sin(349.42 + 36.412478 * k)
        + 0.000110 * Degrees.Sin(84.66 + 18.206239 * k)
        + 0.000062 * Degrees.Sin(141.74 + 53.303771 * k)
        + 0.000060 * Degrees.Sin(207.14 + 2.453732 * k)
        + 0.000056 * Degrees.Sin(154.84 + 7.306860 * k)
        + 0.000047 * Degrees.Sin(34.52 + 27.261239 * k)
        + 0.000042 * Degrees.Sin(207.19 + 0.121824 * k)
        + 0.000040 * Degrees.Sin(291.34 + 1.844379 * k)
        + 0.000037 * Degrees.Sin(161.72 + 24.198154 * k)
        + 0.000035 * Degrees.Sin(239.56 + 25.513099 * k)
        + 0.000023 * Degrees.Sin(331.55 + 3.592518 * k);

    // M = Sun's mean anomaly, M' = Moon's mean anomaly, F = Moon's argument of latitude,
    // Omega = longitude of the ascending node of the lunar orbit. All in degrees.
    private readonly record struct PhaseArguments(
        double SunAnomalyDeg,
        double MoonAnomalyDeg,
        double MoonLatitudeArgumentDeg,
        double AscendingNodeDeg);

    // One periodic term: Coefficient * E^EccentricityPower * sin(SunAnomaly*M + MoonAnomaly*M' + MoonLatitudeArgument*F + AscendingNode*Omega).
    private readonly record struct PhaseTerm(
        double Coefficient,
        int EccentricityPower,
        int SunAnomaly,
        int MoonAnomaly,
        int MoonLatitudeArgument,
        int AscendingNode = 0);

    // Meeus, ch. 49, New Moon corrections, in the book's order.
    private static readonly PhaseTerm[] NewMoonTerms =
    [
        new(-0.40720, 0, 0, 1, 0),
        new(0.17241, 1, 1, 0, 0),
        new(0.01608, 0, 0, 2, 0),
        new(0.01039, 0, 0, 0, 2),
        new(0.00739, 1, -1, 1, 0),
        new(-0.00514, 1, 1, 1, 0),
        new(0.00208, 2, 2, 0, 0),
        new(-0.00111, 0, 0, 1, -2),
        new(-0.00057, 0, 0, 1, 2),
        new(0.00056, 1, 1, 2, 0),
        new(-0.00042, 0, 0, 3, 0),
        new(0.00042, 1, 1, 0, 2),
        new(0.00038, 1, 1, 0, -2),
        new(-0.00024, 1, -1, 2, 0),
        new(-0.00017, 0, 0, 0, 0, AscendingNode: 1),
        new(-0.00007, 0, 2, 1, 0),
        new(0.00004, 0, 0, 2, -2),
        new(0.00004, 0, 3, 0, 0),
        new(0.00003, 0, 1, 1, -2),
        new(0.00003, 0, 0, 2, 2),
        new(-0.00003, 0, 1, 1, 2),
        new(0.00003, 0, -1, 1, 2),
        new(-0.00002, 0, -1, 1, -2),
        new(-0.00002, 0, 1, 3, 0),
        new(0.00002, 0, 0, 4, 0),
    ];

    // Meeus, ch. 49, Full Moon corrections, in the book's order.
    private static readonly PhaseTerm[] FullMoonTerms =
    [
        new(-0.40614, 0, 0, 1, 0),
        new(0.17302, 1, 1, 0, 0),
        new(0.01614, 0, 0, 2, 0),
        new(0.01043, 0, 0, 0, 2),
        new(0.00734, 1, -1, 1, 0),
        new(-0.00515, 1, 1, 1, 0),
        new(0.00209, 2, 2, 0, 0),
        new(-0.00111, 0, 0, 1, -2),
        new(-0.00057, 0, 0, 1, 2),
        new(0.00056, 1, 1, 2, 0),
        new(-0.00042, 0, 0, 3, 0),
        new(0.00042, 1, 1, 0, 2),
        new(0.00038, 1, 1, 0, -2),
        new(-0.00024, 1, -1, 2, 0),
        new(-0.00017, 0, 0, 0, 0, AscendingNode: 1),
        new(-0.00007, 0, 2, 1, 0),
        new(0.00004, 0, 0, 2, -2),
        new(0.00004, 0, 3, 0, 0),
        new(0.00003, 0, 1, 1, -2),
        new(0.00003, 0, 0, 2, 2),
        new(-0.00003, 0, 1, 1, 2),
        new(0.00003, 0, -1, 1, 2),
        new(-0.00002, 0, -1, 1, -2),
        new(-0.00002, 0, 1, 3, 0),
        new(0.00002, 0, 0, 4, 0),
    ];

    // Meeus, ch. 49, First and Last Quarter corrections, in the book's order.
    private static readonly PhaseTerm[] QuarterTerms =
    [
        new(-0.62801, 0, 0, 1, 0),
        new(0.17172, 1, 1, 0, 0),
        new(-0.01183, 1, 1, 1, 0),
        new(0.00862, 0, 0, 2, 0),
        new(0.00804, 0, 0, 0, 2),
        new(0.00454, 1, -1, 1, 0),
        new(0.00204, 2, 2, 0, 0),
        new(-0.00180, 0, 0, 1, -2),
        new(-0.00070, 0, 0, 1, 2),
        new(-0.00040, 0, 0, 3, 0),
        new(-0.00034, 1, -1, 2, 0),
        new(0.00032, 1, 1, 0, 2),
        new(0.00032, 1, 1, 0, -2),
        new(-0.00028, 2, 2, 1, 0),
        new(0.00027, 1, 1, 2, 0),
        new(-0.00017, 0, 0, 0, 0, AscendingNode: 1),
        new(-0.00005, 0, -1, 1, -2),
        new(0.00004, 0, 0, 2, 2),
        new(-0.00004, 0, 1, 1, 2),
        new(0.00004, 0, -2, 1, 0),
        new(0.00003, 0, 1, 1, -2),
        new(0.00003, 0, 3, 0, 0),
        new(0.00002, 0, 0, 2, -2),
        new(0.00002, 0, -1, 1, 2),
        new(-0.00002, 0, 1, 3, 0),
    ];
}
