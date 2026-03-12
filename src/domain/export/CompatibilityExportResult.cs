namespace MythicWorldGen.Domain.Export;

/// <summary>
/// Represents a ruleset-specific export payload derived from a neutral world profile.
/// </summary>
public sealed class CompatibilityExportResult
{
    /// <summary>
    /// Gets or sets the target system identifier.
    /// </summary>
    public string TargetSystemId { get; set; } = "system-neutral";

    /// <summary>
    /// Gets or sets the serialized export payload.
    /// </summary>
    public string Payload { get; set; } = string.Empty;
}

