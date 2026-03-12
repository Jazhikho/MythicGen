namespace MythicWorldGen.Domain.Constants;

/// <summary>
/// Central version constants shared across bootstrap contracts.
/// </summary>
public static class Versions
{
    /// <summary>
    /// Gets the project name used in bootstrap metadata.
    /// </summary>
    public const string ProjectName = "MythicWorldGen";

    /// <summary>
    /// Gets the generator version string recorded in provenance.
    /// </summary>
    public const string GeneratorVersion = "0.0.3-cosmology-alpha";

    /// <summary>
    /// Gets the neutral schema version string recorded in provenance.
    /// </summary>
    public const string SchemaVersion = "0.1.0.0-draft";
}
