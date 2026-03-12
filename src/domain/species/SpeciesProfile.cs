namespace MythicWorldGen.Domain.Species;

/// <summary>
/// Describes a sapient species in neutral worldbuilding terms.
/// </summary>
public sealed class SpeciesProfile
{
    /// <summary>
    /// Gets or sets the profile identifier.
    /// </summary>
    public string Id { get; set; } = "bootstrap.species";

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string Name { get; set; } = "Bootstrap Species";

    /// <summary>
    /// Gets or sets the origin model.
    /// </summary>
    public SpeciesOriginModel OriginModel { get; set; } = SpeciesOriginModel.DivineCreation;

    /// <summary>
    /// Gets or sets the average lifespan in years.
    /// </summary>
    public int AverageLifespanYears { get; set; } = 80;

    /// <summary>
    /// Gets or sets the preferred habitat description.
    /// </summary>
    public string HabitatPreference { get; set; } = "Temperate uplands";

    /// <summary>
    /// Gets or sets the magical disposition description.
    /// </summary>
    public string MagicalDisposition { get; set; } = "Moderately receptive to ritual magic";
}

