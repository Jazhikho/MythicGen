using System.Collections.Generic;
using MythicWorldGen.Domain.Conflict;
using MythicWorldGen.Domain.Contact;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Domain.Culture;
using MythicWorldGen.Domain.History;
using MythicWorldGen.Domain.Settlement;
using MythicWorldGen.Domain.Species;

namespace MythicWorldGen.Domain.World;

/// <summary>
/// Represents a neutral, ruleset-agnostic world profile assembled from core domain layers.
/// </summary>
public sealed class WorldProfile
{
    /// <summary>
    /// Gets or sets the world name.
    /// </summary>
    public string WorldName { get; set; } = "Untitled World";

    /// <summary>
    /// Gets or sets the generation spec that created the profile.
    /// </summary>
    public WorldGenerationSpec GenerationSpec { get; set; } = new WorldGenerationSpec();

    /// <summary>
    /// Gets or sets the provenance metadata for the profile.
    /// </summary>
    public GeneratorProvenance Provenance { get; set; } = new GeneratorProvenance();

    /// <summary>
    /// Gets or sets the release-grade cosmology dossier.
    /// </summary>
    public CosmologyDossier CosmologyDossier { get; set; } = new CosmologyDossier();

    /// <summary>
    /// Gets the species profiles currently attached to the world.
    /// </summary>
    public List<SpeciesProfile> Species { get; } = new List<SpeciesProfile>();

    /// <summary>
    /// Gets the culture profiles currently attached to the world.
    /// </summary>
    public List<CultureProfile> Cultures { get; } = new List<CultureProfile>();

    /// <summary>
    /// Gets the contact profiles currently attached to the world.
    /// </summary>
    public List<ContactProfile> Contacts { get; } = new List<ContactProfile>();

    /// <summary>
    /// Gets or sets the current historical timeline.
    /// </summary>
    public HistoricalTimeline History { get; set; } = new HistoricalTimeline();

    /// <summary>
    /// Gets the settlement profiles currently attached to the world.
    /// </summary>
    public List<SettlementProfile> Settlements { get; } = new List<SettlementProfile>();

    /// <summary>
    /// Gets the conflict profiles currently attached to the world.
    /// </summary>
    public List<ConflictProfile> Conflicts { get; } = new List<ConflictProfile>();
}
