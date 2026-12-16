using Meridian.Core.Moon;

namespace Meridian.Web.Components.Moon;

/// <summary>A principal phase (New, First Quarter, Full, Last Quarter) at its instant, as shown on screen.</summary>
/// <param name="Kind">Which principal phase.</param>
/// <param name="Instant">When it happens, in UTC.</param>
/// <param name="IlluminatedFraction">Lit fraction at that instant, from the Core.</param>
public sealed record PrincipalPhase(MoonPhaseKind Kind, DateTimeOffset Instant, double IlluminatedFraction)
{
    /// <summary>First Quarter is lit on the waxing side; Last Quarter on the waning side.</summary>
    public bool IsWaxing => Kind is MoonPhaseKind.NewMoon or MoonPhaseKind.FirstQuarter;
}
