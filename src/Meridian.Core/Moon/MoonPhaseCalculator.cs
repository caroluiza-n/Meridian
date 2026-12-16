namespace Meridian.Core.Moon;

/// <summary>Combines the phase instants and the illumination into what the app shows about the Moon's phase.</summary>
/// <remarks>Phase naming rule: docs/specs/01-moon-phase.md, section "Decisão".</remarks>
public static class MoonPhaseCalculator
{
    private static readonly MoonPhaseKind[] PrincipalPhases =
        [MoonPhaseKind.NewMoon, MoonPhaseKind.FirstQuarter, MoonPhaseKind.FullMoon, MoonPhaseKind.LastQuarter];

    /// <summary>Calculates the Moon's phase at <paramref name="instant"/>.</summary>
    /// <param name="instant">The moment to calculate for. Returned instants are in UTC.</param>
    /// <param name="timeZone">
    /// The user's time zone, used only to decide which calendar day <paramref name="instant"/> falls on,
    /// so that a principal phase name is shown on the day it happens.
    /// </param>
    public static MoonPhaseInfo Calculate(DateTimeOffset instant, TimeZoneInfo timeZone)
    {
        var utcInstant = instant.ToUniversalTime();

        var previousNewMoon = MoonPhaseInstants.Previous(utcInstant, MoonPhaseKind.NewMoon);
        var previousFullMoon = MoonPhaseInstants.Previous(utcInstant, MoonPhaseKind.FullMoon);

        return new MoonPhaseInfo(
            Instant: utcInstant,
            Phase: PhaseName(utcInstant, timeZone),
            IlluminatedFraction: MoonIllumination.FractionAt(utcInstant),
            IsWaxing: previousNewMoon > previousFullMoon,
            AgeDays: (utcInstant - previousNewMoon).TotalDays,
            PreviousNewMoon: previousNewMoon,
            NextNewMoon: MoonPhaseInstants.Next(utcInstant, MoonPhaseKind.NewMoon),
            NextFullMoon: MoonPhaseInstants.Next(utcInstant, MoonPhaseKind.FullMoon));
    }

    private static MoonPhaseName PhaseName(DateTimeOffset utcInstant, TimeZoneInfo timeZone)
    {
        var localDay = LocalDay(utcInstant, timeZone);

        // A principal phase whose instant falls on the same local calendar day wins.
        // Principal phases are about 7 days apart, so at most one can match.
        foreach (var kind in PrincipalPhases)
        {
            var previous = MoonPhaseInstants.Previous(utcInstant, kind);
            var next = MoonPhaseInstants.Next(utcInstant, kind);

            if (LocalDay(previous, timeZone) == localDay || LocalDay(next, timeZone) == localDay)
            {
                return PrincipalName(kind);
            }
        }

        // Otherwise, the intermediate phase after the most recent principal phase.
        var latestKind = PrincipalPhases
            .OrderByDescending(kind => MoonPhaseInstants.Previous(utcInstant, kind))
            .First();

        return latestKind switch
        {
            MoonPhaseKind.NewMoon => MoonPhaseName.WaxingCrescent,
            MoonPhaseKind.FirstQuarter => MoonPhaseName.WaxingGibbous,
            MoonPhaseKind.FullMoon => MoonPhaseName.WaningGibbous,
            _ => MoonPhaseName.WaningCrescent,
        };
    }

    private static DateOnly LocalDay(DateTimeOffset utcInstant, TimeZoneInfo timeZone) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utcInstant, timeZone).DateTime);

    private static MoonPhaseName PrincipalName(MoonPhaseKind kind) => kind switch
    {
        MoonPhaseKind.NewMoon => MoonPhaseName.NewMoon,
        MoonPhaseKind.FirstQuarter => MoonPhaseName.FirstQuarter,
        MoonPhaseKind.FullMoon => MoonPhaseName.FullMoon,
        _ => MoonPhaseName.LastQuarter,
    };
}
