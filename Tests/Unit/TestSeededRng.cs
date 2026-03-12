using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers deterministic behavior of the seeded RNG wrapper.
/// </summary>
public sealed class TestSeededRng : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestSeededRng);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Same seed produces same sequence", SameSeedProducesSameSequence),
            Test("Forked generators remain deterministic", ForkedGeneratorsRemainDeterministic),
        };
    }

    private static void SameSeedProducesSameSequence()
    {
        SeededRng first = new SeededRng(12345);
        SeededRng second = new SeededRng(12345);

        for (int index = 0; index < 10; index += 1)
        {
            int firstValue = first.NextInt(0, 1000);
            int secondValue = second.NextInt(0, 1000);
            AssertEx.Equal(firstValue, secondValue, "Identical seeds must produce identical integer sequences.");
        }
    }

    private static void ForkedGeneratorsRemainDeterministic()
    {
        SeededRng first = new SeededRng(99).Fork("history");
        SeededRng second = new SeededRng(99).Fork("history");

        double firstValue = first.NextDouble();
        double secondValue = second.NextDouble();

        AssertEx.Equal(firstValue, secondValue, "Forked generators with the same parent seed and salt must match.");
    }
}

