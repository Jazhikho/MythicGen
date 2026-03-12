namespace MythicWorldGen.Domain.Culture;

/// <summary>
/// Describes a culture in neutral anthropological terms.
/// </summary>
public sealed class CultureProfile
{
    /// <summary>
    /// Gets or sets the profile identifier.
    /// </summary>
    public string Id { get; set; } = "bootstrap.culture";

    /// <summary>
    /// Gets or sets the culture name.
    /// </summary>
    public string Name { get; set; } = "Bootstrap Culture";

    /// <summary>
    /// Gets or sets the subsistence strategy description.
    /// </summary>
    public string SubsistenceStrategy { get; set; } = "Mixed agro-pastoral";

    /// <summary>
    /// Gets or sets the kinship pattern description.
    /// </summary>
    public string KinshipPattern { get; set; } = "Clan-based descent groups";

    /// <summary>
    /// Gets or sets the primary religious explanation.
    /// </summary>
    public string PrimaryReligion { get; set; } = "Ancestor mediation through temple hearth rites";
}

