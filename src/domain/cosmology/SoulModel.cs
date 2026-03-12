namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Describes how souls are formed, judged, and transformed.
/// </summary>
public sealed class SoulModel
{
    /// <summary>
    /// Gets or sets the source of souls.
    /// </summary>
    public string SoulOrigin { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the post-death transition.
    /// </summary>
    public string PostDeathPath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the relationship between living people and ancestors.
    /// </summary>
    public string AncestorRelationship { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the principal metaphysical risk.
    /// </summary>
    public string SoulRisk { get; set; } = string.Empty;
}

