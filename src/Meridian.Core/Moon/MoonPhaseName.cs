namespace Meridian.Core.Moon;

/// <summary>
/// The name of the Moon phase shown to the user. A principal phase name is used only on the calendar day
/// when that phase happens; on other days, the intermediate name applies (see docs/specs/01-moon-phase.md).
/// </summary>
public enum MoonPhaseName
{
    NewMoon,
    WaxingCrescent,
    FirstQuarter,
    WaxingGibbous,
    FullMoon,
    WaningGibbous,
    LastQuarter,
    WaningCrescent,
}
