using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.Surface;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers SurfacePipeline run and determinism.
/// </summary>
public sealed class TestSurfacePipeline : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestSurfacePipeline);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Pipeline run produces SurfacePackage", PipelineRunProducesSurfacePackage),
            Test("Pipeline is deterministic for same seed", PipelineDeterministicSameSeed),
        };
    }

    private static void PipelineRunProducesSurfacePackage()
    {
        SurfacePipeline pipeline = PipelineRegistration.CreateDefaultPipeline();
        WorldSpec spec = new WorldSpec
        {
            Seed = 42,
            Resolution = "low",
            LandFraction = 0.30,
        };

        SeededRng rng = new SeededRng(spec.Seed);
        WorldState state = pipeline.Run(spec, rng);

        AssertEx.NotNull(state.SurfacePackage, "Pipeline must produce SurfacePackage.");
        SurfaceDataPackage pkg = state.SurfacePackage!;
        AssertEx.True(pkg.Metadata.Width > 0, "Package width must be positive.");
        AssertEx.True(pkg.Metadata.Height > 0, "Package height must be positive.");
        AssertEx.NotNull(pkg.HeightLayer, "Height layer must be set.");
        AssertEx.Equal(state.W * state.H, pkg.HeightLayer!.Length, "Height layer length must match grid.");
    }

    private static void PipelineDeterministicSameSeed()
    {
        SurfacePipeline pipeline = PipelineRegistration.CreateDefaultPipeline();
        WorldSpec spec = new WorldSpec
        {
            Seed = 12345,
            Resolution = "low",
            LandFraction = 0.25,
        };

        SeededRng rng1 = new SeededRng(spec.Seed);
        WorldState state1 = pipeline.Run(spec, rng1);

        SeededRng rng2 = new SeededRng(spec.Seed);
        WorldState state2 = pipeline.Run(spec, rng2);

        AssertEx.NotNull(state1.SurfacePackage, "Run 1 must produce SurfacePackage.");
        AssertEx.NotNull(state2.SurfacePackage, "Run 2 must produce SurfacePackage.");
        float[] h1 = state1.SurfacePackage!.HeightLayer!;
        float[] h2 = state2.SurfacePackage!.HeightLayer!;
        AssertEx.Equal(h1.Length, h2.Length, "Heights length must match.");
        for (int i = 0; i < h1.Length; i += 1)
        {
            AssertEx.Equal(h1[i], h2[i], $"Height at {i} must match.");
        }
    }
}
