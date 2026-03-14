using Godot;
using MythicWorldGen.App.Surface;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Views;

/// <summary>
/// SurfaceView preview screen with params, Generate, globe, 2D debug panel, and mode selector.
/// </summary>
public partial class SurfacePreview : Control
{
    /// <summary>
    /// Emitted when the user requests return to the welcome screen.
    /// </summary>
    [Signal]
    public delegate void ReturnRequestedEventHandler();

    private SurfaceGlobePreviewNode? _globe;
    private SurfaceDebugPreviewNode? _debugPreview;
    private OptionButton? _modePicker;
    private SpinBox? _seedSpinBox;
    private OptionButton? _resolutionOption;
    private SpinBox? _landFractionSpinBox;
    private Button? _generateButton;

    /// <summary>
    /// Wires controls, populates resolution options, and loads an initial sample.
    /// </summary>
    public override void _Ready()
    {
        _globe = GetNodeOrNull<SurfaceGlobePreviewNode>("Main/GlobePanel/Globe");
        _debugPreview = GetNodeOrNull<SurfaceDebugPreviewNode>("Main/DebugPanel/VBox/DebugPreview");
        _modePicker = GetNodeOrNull<OptionButton>("Main/DebugPanel/VBox/ModePicker");
        _seedSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/VBox/SeedRow/SeedSpinBox");
        _resolutionOption = GetNodeOrNull<OptionButton>("Main/DebugPanel/VBox/ResolutionRow/ResolutionOption");
        _landFractionSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/VBox/LandFractionRow/LandFractionSpinBox");
        _generateButton = GetNodeOrNull<Button>("Main/DebugPanel/VBox/GenerateButton");
        Button? backButton = GetNodeOrNull<Button>("Main/DebugPanel/VBox/BackButton");

        if (_resolutionOption != null)
        {
            _resolutionOption.Clear();
            _resolutionOption.AddItem("Low");
            _resolutionOption.AddItem("Medium");
            _resolutionOption.AddItem("High");
            _resolutionOption.AddItem("Ultra");
            _resolutionOption.Selected = 1;
        }

        if (_modePicker != null)
        {
            _modePicker.Clear();
            _modePicker.AddItem("Beauty");
            _modePicker.AddItem("Debug");
            _modePicker.AddItem("Analysis");
            _modePicker.ItemSelected += OnModeSelected;
        }

        if (_generateButton != null)
        {
            _generateButton.Pressed += OnGeneratePressed;
        }

        if (backButton != null)
        {
            backButton.Pressed += OnBackPressed;
        }

        LoadSamplePackage();
    }

    private void OnGeneratePressed()
    {
        WorldSpec spec = BuildSpecFromUi();
        SurfacePipeline pipeline = PipelineRegistration.CreateDefaultPipeline();
        SeededRng rng = new SeededRng(spec.Seed);
        WorldState state = pipeline.Run(spec, rng);

        if (state.SurfacePackage == null)
        {
            return;
        }

        if (_globe != null)
        {
            _globe.SetPackage(state.SurfacePackage);
        }

        if (_debugPreview != null)
        {
            _debugPreview.SetPackage(state.SurfacePackage);
        }
    }

    private WorldSpec BuildSpecFromUi()
    {
        int seed = 42;
        if (_seedSpinBox != null)
        {
            seed = (int)_seedSpinBox.Value;
        }

        string resolution = "medium";
        if (_resolutionOption != null)
        {
            int idx = (int)_resolutionOption.Selected;
            if (idx == 0)
            {
                resolution = "low";
            }
            else if (idx == 1)
            {
                resolution = "medium";
            }
            else if (idx == 2)
            {
                resolution = "high";
            }
            else if (idx == 3)
            {
                resolution = "ultra";
            }
        }

        double landFraction = 0.30;
        if (_landFractionSpinBox != null)
        {
            landFraction = _landFractionSpinBox.Value / 100.0;
        }

        return new WorldSpec
        {
            Seed = seed,
            Resolution = resolution,
            LandFraction = landFraction,
        };
    }

    private void LoadSamplePackage()
    {
        SurfaceDataPackage package = SurfaceDataPackage.CreateSample(128, 64);

        if (_globe != null)
        {
            _globe.SetPackage(package);
        }

        if (_debugPreview != null)
        {
            _debugPreview.SetPackage(package);
        }
    }

    private void OnModeSelected(long index)
    {
        if (_globe == null)
        {
            return;
        }

        if (index == 0)
        {
            _globe.CurrentProfile = RenderProfile.Beauty;
        }
        else if (index == 1)
        {
            _globe.CurrentProfile = RenderProfile.Debug;
        }
        else if (index == 2)
        {
            _globe.CurrentProfile = RenderProfile.Analysis;
        }
    }

    private void OnBackPressed()
    {
        EmitSignal(SignalName.ReturnRequested);
    }
}
