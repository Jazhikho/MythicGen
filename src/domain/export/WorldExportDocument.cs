using MythicWorldGen.Domain.World;

namespace MythicWorldGen.Domain.Export;

/// <summary>
/// Represents serialized export content for a world dossier.
/// </summary>
public sealed class WorldExportDocument
{
    /// <summary>
    /// Gets or sets the export format identifier.
    /// </summary>
    public string ExportFormatId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file extension without the leading period.
    /// </summary>
    public string FileExtension { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the serialized document content.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the provenance used for this export.
    /// </summary>
    public GeneratorProvenance Provenance { get; set; } = new GeneratorProvenance();
}
