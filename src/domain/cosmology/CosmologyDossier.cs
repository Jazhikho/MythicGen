using System.Collections.Generic;

namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Represents the structured cosmology packet generated for the release slice.
/// </summary>
public sealed class CosmologyDossier
{
    /// <summary>
    /// Gets or sets the selected cosmology archetype.
    /// </summary>
    public CosmologyArchetype Archetype { get; set; } = new CosmologyArchetype();

    /// <summary>
    /// Gets or sets the creation or origin frame.
    /// </summary>
    public string CreationOriginFrame { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the divine order profile.
    /// </summary>
    public DivineOrderProfile DivineOrder { get; set; } = new DivineOrderProfile();

    /// <summary>
    /// Gets or sets the soul model.
    /// </summary>
    public SoulModel SoulModel { get; set; } = new SoulModel();

    /// <summary>
    /// Gets or sets the resurrection rule set.
    /// </summary>
    public ResurrectionRuleSet ResurrectionRules { get; set; } = new ResurrectionRuleSet();

    /// <summary>
    /// Gets or sets the sacred geography profile.
    /// </summary>
    public SacredGeographyProfile SacredGeography { get; set; } = new SacredGeographyProfile();

    /// <summary>
    /// Gets or sets the monster ontology profile.
    /// </summary>
    public MonsterOntologyProfile MonsterOntology { get; set; } = new MonsterOntologyProfile();

    /// <summary>
    /// Gets the cosmological tensions or contradictions.
    /// </summary>
    public List<string> CosmologicalTensions { get; } = new List<string>();

    /// <summary>
    /// Gets or sets the story hook set.
    /// </summary>
    public StoryHookSet StoryHooks { get; set; } = new StoryHookSet();

    /// <summary>
    /// Gets the future implication notes.
    /// </summary>
    public List<string> FutureImplications { get; } = new List<string>();
}

