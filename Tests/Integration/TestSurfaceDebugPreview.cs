using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MythicWorldGen.App.Surface;
using MythicWorldGen.App.Views;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.Surface;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Integration;

/// <summary>
/// Covers SurfaceDebugPreviewNode, SurfaceTextureBuilder, and SurfaceGlobePreviewNode integration.
/// </summary>
public sealed class TestSurfaceDebugPreview : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestSurfaceDebugPreview);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Debug preview builds and displays package", DebugPreviewBuildsAndDisplaysPackageAsync),
            Test("Globe preview builds and displays package", GlobePreviewBuildsAndDisplaysPackageAsync),
            Test("Globe preview switches render modes", GlobePreviewSwitchesRenderModesAsync),
            Test("Atlas preview builds and displays generated state", AtlasPreviewBuildsAndDisplaysStateAsync),
            Test("Surface preview screen loads and displays generated previews", SurfacePreviewScreenLoadsAsync),
        };
    }

    private static async Task DebugPreviewBuildsAndDisplaysPackageAsync()
    {
        SurfaceDebugPreviewNode preview = await IntegrationTestUtils.AddSceneToRootAsync<SurfaceDebugPreviewNode>("res://src/app/surface/SurfaceDebugPreview.tscn");

        SurfaceDataPackage package = SurfaceDataPackage.CreateSample(8, 4);
        preview.SetPackage(package);

        AssertEx.True(preview.HasTextureSet, "SetPackage should build textures and set HasTextureSet.");

        await IntegrationTestUtils.RemoveNodeAsync(preview);
    }

    private static async Task GlobePreviewBuildsAndDisplaysPackageAsync()
    {
        SurfaceGlobePreviewNode globe = await IntegrationTestUtils.AddSceneToRootAsync<SurfaceGlobePreviewNode>("res://src/app/surface/SurfaceGlobePreview.tscn");

        SurfaceDataPackage package = SurfaceDataPackage.CreateSample(16, 8);
        globe.SetPackage(package);

        AssertEx.True(globe.HasTextureSet, "SetPackage should apply material and set HasTextureSet.");

        AssertEx.NotNull(globe.GetMapTexture(), "Globe preview should expose a map texture after SetPackage.");

        await IntegrationTestUtils.RemoveNodeAsync(globe);
    }

    private static async Task GlobePreviewSwitchesRenderModesAsync()
    {
        SurfaceGlobePreviewNode globe = await IntegrationTestUtils.AddSceneToRootAsync<SurfaceGlobePreviewNode>("res://src/app/surface/SurfaceGlobePreview.tscn");

        SurfaceDataPackage package = SurfaceDataPackage.CreateSample(16, 8);
        globe.SetPackage(package);

        globe.CurrentProfile = RenderProfile.Debug;
        AssertEx.Equal(RenderProfile.Debug, globe.CurrentProfile, "Profile should switch to Debug.");

        globe.CurrentProfile = RenderProfile.Analysis;
        AssertEx.Equal(RenderProfile.Analysis, globe.CurrentProfile, "Profile should switch to Analysis.");

        globe.CurrentProfile = RenderProfile.Beauty;
        AssertEx.Equal(RenderProfile.Beauty, globe.CurrentProfile, "Profile should switch back to Beauty.");

        await IntegrationTestUtils.RemoveNodeAsync(globe);
    }

    private static async Task AtlasPreviewBuildsAndDisplaysStateAsync()
    {
        SurfaceAtlasPreviewNode atlas = await IntegrationTestUtils.AddSceneToRootAsync<SurfaceAtlasPreviewNode>("res://src/app/surface/SurfaceAtlasPreview.tscn");

        SurfacePipeline pipeline = PipelineRegistration.CreateDefaultPipeline();
        WorldSpec spec = new WorldSpec
        {
            Seed = 123,
            Resolution = "low",
            LandFraction = 0.28,
        };

        WorldState state = pipeline.Run(spec, new SeededRng(spec.Seed));
        atlas.SetWorld(state);

        AssertEx.True(atlas.HasAtlas, "Atlas preview should render generated textures.");

        await IntegrationTestUtils.RemoveNodeAsync(atlas);
    }

    private static async Task SurfacePreviewScreenLoadsAsync()
    {
        SurfacePreview preview = await IntegrationTestUtils.AddSceneToRootAsync<SurfacePreview>("res://src/app/surface_preview/SurfacePreview.tscn");

        SurfaceGlobePreviewNode? globe = preview.GetNodeOrNull<SurfaceGlobePreviewNode>("Root/Main/ContentPanel/Margin/ContentVBox/PreviewTabs/GlobeTab/Globe");
        AssertEx.NotNull(globe, "Surface preview must have globe.");
        AssertEx.True(globe!.HasTextureSet, "Globe must display generated package.");

        SurfaceAtlasPreviewNode? atlas = preview.GetNodeOrNull<SurfaceAtlasPreviewNode>("Root/Main/ContentPanel/Margin/ContentVBox/PreviewTabs/AtlasTab/Atlas");
        AssertEx.NotNull(atlas, "Surface preview must have atlas.");
        AssertEx.True(atlas!.HasAtlas, "Atlas must display generated textures.");

        await IntegrationTestUtils.RemoveNodeAsync(preview);
    }
}
