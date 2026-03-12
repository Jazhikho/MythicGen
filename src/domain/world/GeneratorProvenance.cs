using System;
using MythicWorldGen.Domain.Constants;

namespace MythicWorldGen.Domain.World;

/// <summary>
/// Records deterministic provenance for a generated artifact.
/// </summary>
public sealed class GeneratorProvenance
{
    /// <summary>
    /// Gets or sets the generation seed.
    /// </summary>
    public int Seed { get; set; }

    /// <summary>
    /// Gets or sets the generator version string.
    /// </summary>
    public string GeneratorVersion { get; set; } = Versions.GeneratorVersion;

    /// <summary>
    /// Gets or sets the neutral schema version string.
    /// </summary>
    public string SchemaVersion { get; set; } = Versions.SchemaVersion;

    /// <summary>
    /// Gets or sets the source module or generator identifier.
    /// </summary>
    public string SourceId { get; set; } = "bootstrap";

    /// <summary>
    /// Gets or sets the cosmology archetype identifier.
    /// </summary>
    public string ArchetypeId { get; set; } = "unknown";

    /// <summary>
    /// Gets or sets the export format identifier.
    /// </summary>
    public string ExportFormatId { get; set; } = "preview.in_app";

    /// <summary>
    /// Creates a provenance record using the current bootstrap version constants.
    /// </summary>
    /// <param name="seed">Deterministic seed.</param>
    /// <param name="sourceId">Generator or module identifier.</param>
    /// <param name="archetypeId">Cosmology archetype identifier.</param>
    /// <returns>A new provenance record.</returns>
    public static GeneratorProvenance Create(int seed, string sourceId, string archetypeId)
    {
        if (string.IsNullOrWhiteSpace(sourceId))
        {
            throw new ArgumentException("SourceId is required.", nameof(sourceId));
        }

        if (string.IsNullOrWhiteSpace(archetypeId))
        {
            throw new ArgumentException("ArchetypeId is required.", nameof(archetypeId));
        }

        GeneratorProvenance provenance = new GeneratorProvenance();
        provenance.Seed = seed;
        provenance.SourceId = sourceId;
        provenance.ArchetypeId = archetypeId;
        provenance.ExportFormatId = "preview.in_app";
        provenance.GeneratorVersion = Versions.GeneratorVersion;
        provenance.SchemaVersion = Versions.SchemaVersion;
        return provenance;
    }

    /// <summary>
    /// Creates a copy of the provenance with a specific export format identifier.
    /// </summary>
    /// <param name="exportFormatId">Export format identifier.</param>
    /// <returns>A copied provenance record.</returns>
    public GeneratorProvenance WithExportFormat(string exportFormatId)
    {
        if (string.IsNullOrWhiteSpace(exportFormatId))
        {
            throw new ArgumentException("ExportFormatId is required.", nameof(exportFormatId));
        }

        GeneratorProvenance copy = new GeneratorProvenance();
        copy.Seed = Seed;
        copy.GeneratorVersion = GeneratorVersion;
        copy.SchemaVersion = SchemaVersion;
        copy.SourceId = SourceId;
        copy.ArchetypeId = ArchetypeId;
        copy.ExportFormatId = exportFormatId;
        return copy;
    }

    /// <summary>
    /// Validates the provenance record.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(GeneratorVersion))
        {
            throw new InvalidOperationException("GeneratorVersion is required.");
        }

        if (string.IsNullOrWhiteSpace(SchemaVersion))
        {
            throw new InvalidOperationException("SchemaVersion is required.");
        }

        if (string.IsNullOrWhiteSpace(SourceId))
        {
            throw new InvalidOperationException("SourceId is required.");
        }

        if (string.IsNullOrWhiteSpace(ArchetypeId))
        {
            throw new InvalidOperationException("ArchetypeId is required.");
        }

        if (string.IsNullOrWhiteSpace(ExportFormatId))
        {
            throw new InvalidOperationException("ExportFormatId is required.");
        }
    }
}
