namespace MythicWorldGen.Domain.Conflict;

/// <summary>
/// Describes a conflict pressure in neutral structural terms.
/// </summary>
public sealed class ConflictProfile
{
    /// <summary>
    /// Gets or sets the conflict name.
    /// </summary>
    public string Name { get; set; } = "Bootstrap Conflict";

    /// <summary>
    /// Gets or sets the structural driver.
    /// </summary>
    public string StructuralDriver { get; set; } = "Competition over sacred river crossings";

    /// <summary>
    /// Gets or sets the current pressure summary.
    /// </summary>
    public string CurrentPressure { get; set; } = "Pilgrimage rights and toll exemptions remain contested.";
}

