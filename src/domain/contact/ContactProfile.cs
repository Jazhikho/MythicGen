namespace MythicWorldGen.Domain.Contact;

/// <summary>
/// Describes a contact relationship between groups or species.
/// </summary>
public sealed class ContactProfile
{
    /// <summary>
    /// Gets or sets the region identifier.
    /// </summary>
    public string RegionId { get; set; } = "bootstrap.region";

    /// <summary>
    /// Gets or sets the source group identifier.
    /// </summary>
    public string SourceGroupId { get; set; } = "group.a";

    /// <summary>
    /// Gets or sets the target group identifier.
    /// </summary>
    public string TargetGroupId { get; set; } = "group.b";

    /// <summary>
    /// Gets or sets the contact mode description.
    /// </summary>
    public string ContactMode { get; set; } = "Trade with ritual segregation";

    /// <summary>
    /// Gets or sets the current tension summary.
    /// </summary>
    public string TensionNotes { get; set; } = "Boundary disputes persist around burial grounds.";
}

