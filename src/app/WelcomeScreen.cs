using Godot;

namespace MythicWorldGen.App;

/// <summary>
/// Provides the bootstrap landing screen and top-level navigation actions.
/// </summary>
public partial class WelcomeScreen : Control
{
    /// <summary>
    /// Emitted when the user requests the SurfaceView (world map) preview.
    /// </summary>
    [Signal]
    public delegate void OpenSurfacePreviewRequestedEventHandler();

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
        Button surfacePreviewButton = GetNode<Button>("Panel/Content/SurfacePreviewButton");
        Button creditsButton = GetNode<Button>("Panel/Content/CreditsButton");
        Button quitButton = GetNode<Button>("Panel/Content/QuitButton");

        surfacePreviewButton.Pressed += OnSurfacePreviewPressed;
        creditsButton.Pressed += OnCreditsPressed;
        quitButton.Pressed += OnQuitPressed;
    }

    private void OnSurfacePreviewPressed()
    {
        EmitSignal(SignalName.OpenSurfacePreviewRequested);
    }

    private void OnCreditsPressed()
    {
        AcceptDialog creditsDialog = GetNode<AcceptDialog>("CreditsDialog");
        creditsDialog.DialogText = "AI development assistants:\n• Cursor\n• Codex\n\nApplication icon:\nDragon free icon by Icongeek26 (Flaticon).\nhttps://www.flaticon.com/free-icon/dragon_2602964\nUsed under Flaticon License with attribution.";
        creditsDialog.PopupCentered();
    }

    private void OnQuitPressed()
    {
        EmitSignal(SignalName.QuitRequested);
    }
}

