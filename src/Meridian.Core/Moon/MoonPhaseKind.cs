namespace Meridian.Core.Moon;

/// <summary>The four principal Moon phases, each of which happens at a single instant.</summary>
public enum MoonPhaseKind
{
    /// <summary>The Moon is between the Earth and the Sun; its lit side faces away from us.</summary>
    NewMoon,

    /// <summary>A quarter of the cycle after the New Moon; half of the disk is lit, on the right side as seen from the north.</summary>
    FirstQuarter,

    /// <summary>The Earth is between the Sun and the Moon; the whole disk is lit.</summary>
    FullMoon,

    /// <summary>Three quarters of the cycle after the New Moon; the other half of the disk is lit.</summary>
    LastQuarter,
}
