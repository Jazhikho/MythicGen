using Godot;

namespace MythicWorldGen.App;

/// <summary>
/// Provides the bootstrap landing screen and top-level navigation actions.
/// </summary>
public partial class WelcomeScreen : Control
{
    /// <summary>
    /// Emitted when the user requests the world workbench.
    /// </summary>
    [Signal]
    public delegate void OpenWorkbenchRequestedEventHandler();

    /// <summary>
    /// Emitted when the user requests application shutdown.
    /// </summary>
    [Signal]
    public delegate void QuitRequestedEventHandler();

    /// <summary>
    /// Wires button events for the bootstrap screen.
    /// </summary>
    public override void _Ready()
    {
        Button openWorkbenchButton = GetNode<Button>("Panel/Content/OpenWorkbenchButton");
        Button quitButton = GetNode<Button>("Panel/Content/QuitButton");

        openWorkbenchButton.Pressed += OnOpenWorkbenchPressed;
        quitButton.Pressed += OnQuitPressed;
    }

    private void OnOpenWorkbenchPressed()
    {
        EmitSignal(SignalName.OpenWorkbenchRequested);
    }

    private void OnQuitPressed()
    {
        EmitSignal(SignalName.QuitRequested);
    }
}

