using System.Collections.Generic;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.World;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers deterministic dossier generation across the release archetypes.
/// </summary>
public sealed class TestCosmologyGenerator : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestCosmologyGenerator);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Cyclical archetype is deterministic", () => AssertDeterministic(CosmologyArchetypeCatalog.CyclicalCosmosId, 1001)),
            Test("Covenant archetype is deterministic", () => AssertDeterministic(CosmologyArchetypeCatalog.CovenantCosmosId, 2002)),
            Test("Broken archetype is deterministic", () => AssertDeterministic(CosmologyArchetypeCatalog.BrokenCosmosId, 3003)),
        };
    }

    private static void AssertDeterministic(string archetypeId, int seed)
    {
        CosmologyGenerator generator = new CosmologyGenerator();
        WorldProfile first = generator.Generate(CreateSpec(archetypeId, seed), new SeededRng(seed));
        WorldProfile second = generator.Generate(CreateSpec(archetypeId, seed), new SeededRng(seed));

        AssertEx.Equal(first.CosmologyDossier.CreationOriginFrame, second.CosmologyDossier.CreationOriginFrame, "Creation frame should be deterministic.");
        AssertEx.Equal(first.CosmologyDossier.DivineOrder.CosmicArrangement, second.CosmologyDossier.DivineOrder.CosmicArrangement, "Divine arrangement should be deterministic.");
        AssertEx.Equal(first.CosmologyDossier.SoulModel.PostDeathPath, second.CosmologyDossier.SoulModel.PostDeathPath, "Soul path should be deterministic.");
        AssertEx.Equal(first.CosmologyDossier.CosmologicalTensions[0], second.CosmologyDossier.CosmologicalTensions[0], "Tensions should be deterministic.");
        AssertEx.Equal(first.CosmologyDossier.StoryHooks.Hooks[0], second.CosmologyDossier.StoryHooks.Hooks[0], "Story hooks should be deterministic.");
    }

    private static WorldGenerationSpec CreateSpec(string archetypeId, int seed)
    {
        WorldGenerationSpec spec = new WorldGenerationSpec();
        spec.WorldName = "Test World";
        spec.Seed = seed;
        spec.CosmologyArchetypeId = archetypeId;
        spec.OutputProfileId = "writer_and_neutral";
        spec.SchemaId = "mythicworldgen.cosmology-dossier.v1";
        return spec;
    }
}

