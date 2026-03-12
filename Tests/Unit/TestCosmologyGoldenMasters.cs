using System.Collections.Generic;
using System.IO;
using Godot;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.World;
using MythicWorldGen.Services.Export;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Locks fixed-seed JSON dossier exports to bundled sample outputs.
/// </summary>
public sealed class TestCosmologyGoldenMasters : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestCosmologyGoldenMasters);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Cyclical dossier matches golden master", () => AssertGoldenMaster("Aster of Ash", 1001, CosmologyArchetypeCatalog.CyclicalCosmosId)),
            Test("Covenant dossier matches golden master", () => AssertGoldenMaster("The Oath Marches", 2002, CosmologyArchetypeCatalog.CovenantCosmosId)),
            Test("Broken dossier matches golden master", () => AssertGoldenMaster("Shatterhollow", 3003, CosmologyArchetypeCatalog.BrokenCosmosId)),
        };
    }

    private static void AssertGoldenMaster(string worldName, int seed, string archetypeId)
    {
        WorldGenerationSpec spec = new WorldGenerationSpec();
        spec.WorldName = worldName;
        spec.Seed = seed;
        spec.CosmologyArchetypeId = archetypeId;
        spec.OutputProfileId = "writer_and_neutral";
        spec.SchemaId = "mythicworldgen.cosmology-dossier.v1";

        CosmologyGenerator generator = new CosmologyGenerator();
        JsonWorldExporter exporter = new JsonWorldExporter();
        WorldProfile worldProfile = generator.Generate(spec, new SeededRng(seed));
        string actualJson = exporter.Export(worldProfile).Content;

        string filePath = ProjectSettings.GlobalizePath($"res://Content/Samples/CosmologyDossiers/{seed}_{archetypeId}.json");
        string expectedJson = File.ReadAllText(filePath);

        AssertEx.Equal(Normalize(expectedJson), Normalize(actualJson), "Generated JSON should match the bundled golden master.");
    }

    private static string Normalize(string value)
    {
        return value
            .Replace("\r\n", "\n", System.StringComparison.Ordinal)
            .Replace("\\u0027", "'", System.StringComparison.Ordinal)
            .Trim();
    }
}
