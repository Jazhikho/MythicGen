namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Describes if and how death can be reversed.
/// </summary>
public sealed class ResurrectionRuleSet
{
    /// <summary>
    /// Gets or sets a value indicating whether resurrection is possible.
    /// </summary>
    public bool IsPossible { get; set; }

    /// <summary>
    /// Gets or sets who may attempt or receive resurrection.
    /// </summary>
    public string AccessRule { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the cost or price of reversal.
    /// </summary>
    public string Cost { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the social consequence of successful resurrection.
    /// </summary>
    public string SocialConsequence { get; set; } = string.Empty;
}

