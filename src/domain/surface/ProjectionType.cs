namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Projection type for world surface data layout.
/// </summary>
public enum ProjectionType
{
    /// <summary>
    /// Equirectangular (latitude-longitude) projection.
    /// </summary>
    Equirectangular,

    /// <summary>
    /// Flat preview projection for 2D debug.
    /// </summary>
    FlatPreview,
}
