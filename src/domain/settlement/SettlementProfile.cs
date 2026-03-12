namespace MythicWorldGen.Domain.Settlement;

/// <summary>
/// Describes a settlement or polity in neutral worldbuilding terms.
/// </summary>
public sealed class SettlementProfile
{
    /// <summary>
    /// Gets or sets the settlement name.
    /// </summary>
    public string Name { get; set; } = "Bootstrap Settlement";

    /// <summary>
    /// Gets or sets the region name.
    /// </summary>
    public string RegionName { get; set; } = "Bootstrap Region";

    /// <summary>
    /// Gets or sets the legitimacy basis description.
    /// </summary>
    public string LegitimacyBasis { get; set; } = "Temple stewardship";

    /// <summary>
    /// Gets or sets the estimated population.
    /// </summary>
    public int PopulationEstimate { get; set; } = 1000;
}

