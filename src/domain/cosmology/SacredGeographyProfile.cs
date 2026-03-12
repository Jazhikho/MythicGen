namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Describes how cosmology shapes place, pilgrimage, and sacred boundaries.
/// </summary>
public sealed class SacredGeographyProfile
{
    /// <summary>
    /// Gets or sets the sacred landscape pattern.
    /// </summary>
    public string LandscapePattern { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the primary sacred sites.
    /// </summary>
    public string SacredSites { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the pilgrimage or circulation pattern.
    /// </summary>
    public string PilgrimagePattern { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the boundary taboo or geographic prohibition.
    /// </summary>
    public string BoundaryTaboo { get; set; } = string.Empty;
}

