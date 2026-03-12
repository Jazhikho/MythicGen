using MythicWorldGen.Domain.World;

namespace MythicWorldGen.Domain.Export;

/// <summary>
/// Defines a neutral world exporter for a specific output format.
/// </summary>
public interface IWorldExporter
{
    /// <summary>
    /// Gets the export format identifier.
    /// </summary>
    string ExportFormatId { get; }

    /// <summary>
    /// Gets the output file extension without the leading period.
    /// </summary>
    string FileExtension { get; }

    /// <summary>
    /// Exports the provided world profile to a serialized document.
    /// </summary>
    /// <param name="worldProfile">World profile to export.</param>
    /// <returns>A serialized document and metadata.</returns>
    WorldExportDocument Export(WorldProfile worldProfile);
}

