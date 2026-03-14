namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// High-level classification of the world surface rendering assumptions.
/// </summary>
public enum SurfaceType
{
    /// <summary>
    /// Terrestrial world with land and water.
    /// </summary>
    Terrestrial,

    /// <summary>
    /// Predominantly oceanic.
    /// </summary>
    Oceanic,

    /// <summary>
    /// Desert-dominated surface.
    /// </summary>
    Desert,

    /// <summary>
    /// Glacial or ice-dominated.
    /// </summary>
    Glacial,

    /// <summary>
    /// Volcanic surface.
    /// </summary>
    Volcanic,

    /// <summary>
    /// Barren or lifeless.
    /// </summary>
    Barren,

    /// <summary>
    /// Other or unspecified.
    /// </summary>
    Other,
}
