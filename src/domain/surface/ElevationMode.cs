namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// How elevation/height values are interpreted.
/// </summary>
public enum ElevationMode
{
    /// <summary>
    /// Values normalized to 0–1 range.
    /// </summary>
    Normalized,

    /// <summary>
    /// Values in physical units (e.g. meters).
    /// </summary>
    PhysicalUnits,
}
