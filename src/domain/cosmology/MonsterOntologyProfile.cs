namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Describes how monsters or aberrations are understood in the world.
/// </summary>
public sealed class MonsterOntologyProfile
{
    /// <summary>
    /// Gets or sets the origin frame for monsters.
    /// </summary>
    public string OriginFrame { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the classification logic used by cultures.
    /// </summary>
    public string ClassificationLogic { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the dominant containment or response practice.
    /// </summary>
    public string ContainmentPractice { get; set; } = string.Empty;
}

