using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MythicWorldGen.App;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Integration;

/// <summary>
/// Covers bootstrap scene loading and initial navigation state.
/// </summary>
public sealed class TestAppBootstrap : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestAppBootstrap);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Welcome screen boots cleanly", WelcomeScreenBootsCleanlyAsync),
            Test("Main app loads the welcome screen by default", MainAppLoadsWelcomeScreenByDefaultAsync),
        };
    }

    private static async Task WelcomeScreenBootsCleanlyAsync()
    {
        WelcomeScreen screen = await IntegrationTestUtils.AddSceneToRootAsync<WelcomeScreen>("res://src/app/WelcomeScreen.tscn");

        Button surfacePreviewButton = screen.GetNode<Button>("Panel/Content/SurfacePreviewButton");
        Button quitButton = screen.GetNode<Button>("Panel/Content/QuitButton");

        AssertEx.NotNull(surfacePreviewButton, "Welcome screen should expose the SurfaceView preview button.");
        AssertEx.NotNull(quitButton, "Welcome screen should expose the quit button.");

        await IntegrationTestUtils.RemoveNodeAsync(screen);
    }

    private static async Task MainAppLoadsWelcomeScreenByDefaultAsync()
    {
        MainApp mainApp = await IntegrationTestUtils.AddSceneToRootAsync<MainApp>("res://src/app/MainApp.tscn");

        Control screenContainer = mainApp.GetNode<Control>("ScreenContainer");
        AssertEx.Equal(1, screenContainer.GetChildCount(), "Main app should load exactly one initial screen.");
        AssertEx.True(screenContainer.GetChild(0) is WelcomeScreen, "Main app should show the welcome screen on boot.");

        await IntegrationTestUtils.RemoveNodeAsync(mainApp);
    }
}

