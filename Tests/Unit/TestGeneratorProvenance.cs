using System.Collections.Generic;
using System.Text.Json;
using MythicWorldGen.Domain.World;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers provenance round-trip serialization and validation.
/// </summary>
public sealed class TestGeneratorProvenance : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestGeneratorProvenance);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Provenance serializes and deserializes", ProvenanceSerializesAndDeserializes),
        };
    }

    private static void ProvenanceSerializesAndDeserializes()
    {
        GeneratorProvenance provenance = GeneratorProvenance.Create(42, "tests.provenance", "cyclical_cosmos");
        provenance.Validate();

        string json = JsonSerializer.Serialize(provenance);
        GeneratorProvenance? rehydrated = JsonSerializer.Deserialize<GeneratorProvenance>(json);

        AssertEx.NotNull(rehydrated, "Deserialized provenance should not be null.");
        AssertEx.Equal(provenance.Seed, rehydrated!.Seed, "Seed should survive round-trip serialization.");
        AssertEx.Equal(provenance.SourceId, rehydrated.SourceId, "SourceId should survive round-trip serialization.");
        AssertEx.Equal(provenance.SchemaVersion, rehydrated.SchemaVersion, "SchemaVersion should survive round-trip serialization.");
        AssertEx.Equal(provenance.ArchetypeId, rehydrated.ArchetypeId, "ArchetypeId should survive round-trip serialization.");
    }
}
