using System;
using Godot;

namespace MythicWorldGen.App;

/// <summary>
/// Root application scene for the MythicWorldGen bootstrap shell.
/// </summary>
public partial class MainApp : Control
{
    private const string WelcomeScreenScenePath = "res://src/app/WelcomeScreen.tscn";
    private const string WorldWorkbenchScenePath = "res://src/app/world_workbench/WorldWorkbench.tscn";

    private Control? _currentScreen;
    private Control? _screenContainer;

    /// <summary>
    /// Initializes the bootstrap navigation shell.
    /// </summary>
    public override void _Ready()
    {
        _screenContainer = GetNode<Control>("ScreenContainer");
        ShowWelcomeScreen();
    }

    private void ShowWelcomeScreen()
    {
        WelcomeScreen welcomeScreen = LoadScene<WelcomeScreen>(WelcomeScreenScenePath);
        welcomeScreen.OpenWorkbenchRequested += OnOpenWorkbenchRequested;
        welcomeScreen.QuitRequested += OnQuitRequested;
        SetCurrentScreen(welcomeScreen);
    }

    private void ShowWorldWorkbench()
    {
        WorldWorkbench worldWorkbench = LoadScene<WorldWorkbench>(WorldWorkbenchScenePath);
        worldWorkbench.ReturnRequested += OnReturnRequested;
        SetCurrentScreen(worldWorkbench);
    }

    private void SetCurrentScreen(Control screen)
    {
        if (_screenContainer == null)
        {
            throw new InvalidOperationException("ScreenContainer is not available.");
        }

        if (_currentScreen != null)
        {
            _currentScreen.QueueFree();
            _currentScreen = null;
        }

        _currentScreen = screen;
        _screenContainer.AddChild(screen);
    }

    private void OnOpenWorkbenchRequested()
    {
        ShowWorldWorkbench();
    }

    private void OnReturnRequested()
    {
        ShowWelcomeScreen();
    }

    private void OnQuitRequested()
    {
        GetTree().Quit();
    }

    private static T LoadScene<T>(string scenePath)
        where T : Node
    {
        PackedScene? packedScene = ResourceLoader.Load<PackedScene>(scenePath);
        if (packedScene == null)
        {
            throw new InvalidOperationException($"Unable to load scene: {scenePath}");
        }

        T? scene = packedScene.InstantiateOrNull<T>();
        if (scene == null)
        {
            throw new InvalidOperationException($"Unable to instantiate scene: {scenePath}");
        }

        return scene;
    }
}

