using System.Collections.Generic;
using MythicWorldGen.Domain.World;

namespace MythicWorldGen.Services.Persistence;

/// <summary>
/// Defines a lightweight manifest that records provenance for generated outputs.
/// </summary>
public sealed class ProvenanceManifest
{
    /// <summary>
    /// Gets or sets the world identifier.
    /// </summary>
    public string WorldId { get; set; } = "bootstrap-world";

    /// <summary>
    /// Gets or sets the output kind for the manifest.
    /// </summary>
    public string OutputKind { get; set; } = "world-profile";

    /// <summary>
    /// Gets or sets the generation provenance.
    /// </summary>
    public GeneratorProvenance Provenance { get; set; } = new GeneratorProvenance();

    /// <summary>
    /// Gets the source modules that contributed to the output.
    /// </summary>
    public List<string> SourceModules { get; } = new List<string>();
}

