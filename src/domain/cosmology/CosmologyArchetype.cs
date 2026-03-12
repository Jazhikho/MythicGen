namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Describes a release archetype for cosmology generation.
/// </summary>
public sealed class CosmologyArchetype
{
    /// <summary>
    /// Gets or sets the stable archetype identifier.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the short summary shown in the UI.
    /// </summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the core tension pattern used by the archetype.
    /// </summary>
    public string TensionPattern { get; set; } = string.Empty;
}

