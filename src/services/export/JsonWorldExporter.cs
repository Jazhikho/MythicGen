using System;
using System.Text.Json;
using MythicWorldGen.Domain.Export;
using MythicWorldGen.Domain.World;

namespace MythicWorldGen.Services.Export;

/// <summary>
/// Exports neutral world data to versioned JSON.
/// </summary>
public sealed class JsonWorldExporter : IWorldExporter
{
    private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
    };

    /// <inheritdoc />
    public string ExportFormatId => "json.cosmology_dossier.v1";

    /// <inheritdoc />
    public string FileExtension => "json";

    /// <inheritdoc />
    public WorldExportDocument Export(WorldProfile worldProfile)
    {
        if (worldProfile == null)
        {
            throw new ArgumentNullException(nameof(worldProfile));
        }

        GeneratorProvenance originalProvenance = worldProfile.Provenance;
        worldProfile.Provenance = worldProfile.Provenance.WithExportFormat(ExportFormatId);
        string content;

        try
        {
            content = JsonSerializer.Serialize(worldProfile, SerializerOptions);
        }
        finally
        {
            worldProfile.Provenance = originalProvenance;
        }

        WorldExportDocument document = new WorldExportDocument();
        document.ExportFormatId = ExportFormatId;
        document.FileExtension = FileExtension;
        document.Content = content;
        document.Provenance = worldProfile.Provenance.WithExportFormat(ExportFormatId);
        return document;
    }
}
