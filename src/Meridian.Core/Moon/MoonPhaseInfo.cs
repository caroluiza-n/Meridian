namespace Meridian.Core.Moon;

/// <summary>The state of the Moon's phase at a given instant. All instants are in UTC.</summary>
/// <param name="Instant">The instant that was queried.</param>
/// <param name="Phase">The phase name for the user's calendar day.</param>
/// <param name="IlluminatedFraction">Fraction of the disk that is lit, from 0 (new) to 1 (full).</param>
/// <param name="IsWaxing">True between a New Moon and the following Full Moon.</param>
/// <param name="AgeDays">Days since the most recent New Moon.</param>
/// <param name="PreviousNewMoon">The most recent New Moon at or before <paramref name="Instant"/>.</param>
/// <param name="NextNewMoon">The first New Moon after <paramref name="Instant"/>.</param>
/// <param name="NextFullMoon">The first Full Moon after <paramref name="Instant"/>.</param>
public sealed record MoonPhaseInfo(
    DateTimeOffset Instant,
    MoonPhaseName Phase,
    double IlluminatedFraction,
    bool IsWaxing,
    double AgeDays,
    DateTimeOffset PreviousNewMoon,
    DateTimeOffset NextNewMoon,
    DateTimeOffset NextFullMoon);
