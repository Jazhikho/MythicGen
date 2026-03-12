namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Represents a weighted text choice used by the deterministic cosmology generator.
/// </summary>
public sealed class WeightedTextOption
{
    /// <summary>
    /// Gets or sets the weighted text value.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the weight.
    /// </summary>
    public int Weight { get; set; } = 1;
}

