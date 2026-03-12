namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Describes divine organization and how it legitimizes mortal order.
/// </summary>
public sealed class DivineOrderProfile
{
    /// <summary>
    /// Gets or sets the arrangement of cosmic power.
    /// </summary>
    public string CosmicArrangement { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the rule for mortal legitimacy.
    /// </summary>
    public string MortalLegitimacy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the key ritual obligation.
    /// </summary>
    public string RitualObligation { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the failure mode when the order is ignored.
    /// </summary>
    public string FailureMode { get; set; } = string.Empty;
}

