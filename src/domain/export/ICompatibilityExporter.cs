using MythicWorldGen.Domain.World;

namespace MythicWorldGen.Domain.Export;

/// <summary>
/// Defines a ruleset-specific exporter that consumes neutral world data.
/// </summary>
public interface ICompatibilityExporter
{
    /// <summary>
    /// Gets the exporter identifier.
    /// </summary>
    string ExporterId { get; }

    /// <summary>
    /// Gets the target system identifier.
    /// </summary>
    string TargetSystemId { get; }

    /// <summary>
    /// Exports the provided world profile into a system-specific payload.
    /// </summary>
    /// <param name="worldProfile">Neutral world profile to export.</param>
    /// <returns>A ruleset-specific export payload.</returns>
    CompatibilityExportResult Export(WorldProfile worldProfile);
}

