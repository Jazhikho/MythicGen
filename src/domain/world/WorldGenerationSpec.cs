using System;
using MythicWorldGen.Domain.Cosmology;

namespace MythicWorldGen.Domain.World;

/// <summary>
/// Defines neutral world-generation inputs for bootstrap and future generators.
/// </summary>
public sealed class WorldGenerationSpec
{
    /// <summary>
    /// Gets or sets the user-facing world name.
    /// </summary>
    public string WorldName { get; set; } = "Untitled World";

    /// <summary>
    /// Gets or sets the deterministic seed for generation.
    /// </summary>
    public int Seed { get; set; } = 1;

    /// <summary>
    /// Gets or sets the selected cosmology archetype identifier.
    /// </summary>
    public string CosmologyArchetypeId { get; set; } = CosmologyArchetypeCatalog.CyclicalCosmosId;

    /// <summary>
    /// Gets or sets the desired export profile for the generated dossier.
    /// </summary>
    public string OutputProfileId { get; set; } = "writer_and_neutral";

    /// <summary>
    /// Gets or sets the neutral schema identifier.
    /// </summary>
    public string SchemaId { get; set; } = "mythicworldgen.cosmology-dossier.v1";

    /// <summary>
    /// Validates the bootstrap generation specification.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(WorldName))
        {
            throw new InvalidOperationException("WorldName is required.");
        }

        if (string.IsNullOrWhiteSpace(CosmologyArchetypeId))
        {
            throw new InvalidOperationException("CosmologyArchetypeId is required.");
        }

        if (string.IsNullOrWhiteSpace(OutputProfileId))
        {
            throw new InvalidOperationException("OutputProfileId is required.");
        }

        if (string.IsNullOrWhiteSpace(SchemaId))
        {
            throw new InvalidOperationException("SchemaId is required.");
        }
    }
}
