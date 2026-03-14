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
    private SpinBox? _radiusSpinBox;
    private SpinBox? _axialTiltSpinBox;
    private SpinBox? _maxElevSpinBox;
    private SpinBox? _maxDepthSpinBox;
    private SpinBox? _targetContSpinBox;
    private SpinBox? _mountainPctSpinBox;
    private SpinBox? _roughnessSpinBox;
    private CheckBox? _polarIceCheck;
    private SpinBox? _avgTempSpinBox;
    private SpinBox? _ariditySpinBox;
    private SpinBox? _riverDensitySpinBox;
    private Button? _generateButton;
    private Button? _expandMapButton;
    private Label? _summaryText;

    /// <summary>
    /// Wires controls, populates resolution options, and loads an initial sample.
    /// </summary>
    public override void _Ready()
    {
        _globe = GetNodeOrNull<SurfaceGlobePreviewNode>("Main/GlobePanel/Globe");
        _debugPreview = GetNodeOrNull<SurfaceDebugPreviewNode>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/DebugPreview");
        _modePicker = GetNodeOrNull<OptionButton>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ModePicker");
        _seedSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/SeedRow/SeedSpinBox");
        _resolutionOption = GetNodeOrNull<OptionButton>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/ResolutionRow/ResolutionOption");
        _landFractionSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/LandFractionRow/LandFractionSpinBox");
        _radiusSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/RadiusRow/RadiusSpinBox");
        _axialTiltSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/AxialTiltRow/AxialTiltSpinBox");
        _maxElevSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/MaxElevRow/MaxElevSpinBox");
        _maxDepthSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/MaxDepthRow/MaxDepthSpinBox");
        _targetContSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/TargetContRow/TargetContSpinBox");
        _mountainPctSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/MountainPctRow/MountainPctSpinBox");
        _roughnessSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/RoughnessRow/RoughnessSpinBox");
        _polarIceCheck = GetNodeOrNull<CheckBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/PolarIceRow/PolarIceCheck");
        _avgTempSpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/AvgTempRow/AvgTempSpinBox");
        _ariditySpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/AridityRow/AriditySpinBox");
        _riverDensitySpinBox = GetNodeOrNull<SpinBox>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/RiverDensityRow/RiverDensitySpinBox");
        _generateButton = GetNodeOrNull<Button>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/GenerateButton");
        _expandMapButton = GetNodeOrNull<Button>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/ParamsScroll/VBox/ExpandMapButton");
        _summaryText = GetNodeOrNull<Label>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/SummaryScroll/SummaryText");
        Button? backButton = GetNodeOrNull<Button>("Main/DebugPanel/Margin/RightPanelScroll/RightVBox/BackButton");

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

        if (_expandMapButton != null)
        {
            _expandMapButton.Pressed += OnExpandMapPressed;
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

        UpdateSummary(spec, state);
    }

    private void UpdateSummary(WorldSpec spec, WorldState state)
    {
        if (_summaryText == null)
        {
            return;
        }

        SurfaceAnalysisReport? report = state.AnalysisReport;
        if (report == null)
        {
            _summaryText.Text = "Generate a world to see continent count, water bodies, mountains, rivers, and climate.";
            return;
        }

        int landCells = 0;
        if (state.LandMask != null)
        {
            for (int i = 0; i < state.LandMask.Length; i += 1)
            {
                if (state.LandMask[i])
                {
                    landCells += 1;
                }
            }
        }

        double landPct = state.CellCount > 0 ? (100.0 * landCells / state.CellCount) : 0;
        double waterPct = 100.0 - landPct;

        float avgTempC = float.NaN;
        if (state.Temperature != null && state.LandMask != null)
        {
            double sum = 0;
            int n = 0;
            for (int i = 0; i < state.Temperature.Length; i += 1)
            {
                if (state.LandMask[i])
                {
                    sum += state.Temperature[i];
                    n += 1;
                }
            }

            if (n > 0)
            {
                avgTempC = (float)(sum / n);
            }
        }

        float avgPrecipMm = float.NaN;
        if (state.Precipitation != null && state.LandMask != null)
        {
            double sum = 0;
            int n = 0;
            for (int i = 0; i < state.Precipitation.Length; i += 1)
            {
                if (state.LandMask[i])
                {
                    sum += state.Precipitation[i];
                    n += 1;
                }
            }

            if (n > 0)
            {
                avgPrecipMm = (float)(sum / n);
            }
        }

        float highestM = float.NaN;
        float deepestM = float.NaN;
        if (state.ElevationM != null && state.LandMask != null)
        {
            float landMax = float.MinValue;
            float oceanMin = float.MaxValue;
            for (int i = 0; i < state.ElevationM.Length; i += 1)
            {
                float e = state.ElevationM[i];
                if (state.LandMask[i] && e > landMax)
                {
                    landMax = e;
                }

                if (!state.LandMask[i] && e < oceanMin)
                {
                    oceanMin = e;
                }
            }

            if (landMax > float.MinValue)
            {
                highestM = landMax;
            }

            if (oceanMin < float.MaxValue)
            {
                deepestM = -oceanMin;
            }
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append("Seed: ");
        sb.Append(spec.Seed);
        sb.Append("  |  Radius: ");
        sb.Append(spec.RadiusKm.ToString("N0"));
        sb.Append(" km");
        sb.Append("\nCircumf. ");
        sb.Append(state.CircumferenceKm.ToString("N0"));
        sb.Append(" km  |  Surface ");
        sb.Append(state.SurfaceAreaKm2.ToString("N0"));
        sb.Append(" km²");
        sb.Append("\nGrid ");
        sb.Append(state.W);
        sb.Append("×");
        sb.Append(state.H);
        sb.Append("  (");
        sb.Append(state.CellKmX.ToString("N0"));
        sb.Append("×");
        sb.Append(state.CellKmY.ToString("N0"));
        sb.Append(" km/cell)");
        sb.Append("\nLand ");
        sb.Append(landPct.ToString("F1"));
        sb.Append("% / Water ");
        sb.Append(waterPct.ToString("F1"));
        sb.Append("%  (target ");
        sb.Append((spec.LandFraction * 100).ToString("F1"));
        sb.Append("% land)");
        sb.Append("\nContinents: ");
        sb.Append(report.ContinentCount);
        sb.Append("  |  Major isl: ");
        sb.Append(report.MajorIslandCount);
        sb.Append("  |  Minor isl: ");
        sb.Append(report.MinorIslandCount);
        sb.Append("\nOceans: ");
        sb.Append(report.OceanCount);
        sb.Append("  |  Seas: ");
        sb.Append(report.SeaCount);
        sb.Append("  |  Lakes: ");
        sb.Append(report.LakeCount);
        sb.Append("\nMountain ranges: ");
        sb.Append(report.MountainRangeCount);
        sb.Append("  |  Major rivers: ");
        sb.Append(report.MajorRiverCount);
        if (!float.IsNaN(avgTempC))
        {
            sb.Append("\nAvg land temp: ");
            sb.Append(avgTempC.ToString("F1"));
            sb.Append(" °C (target ");
            sb.Append(spec.AvgLandTempC.ToString("F1"));
            sb.Append(" °C)");
        }

        if (!float.IsNaN(avgPrecipMm))
        {
            sb.Append("\nAvg land precip: ");
            sb.Append(avgPrecipMm.ToString("F2"));
            sb.Append(" (rel)");
        }

        if (!float.IsNaN(highestM))
        {
            sb.Append("\nHighest: ");
            sb.Append(highestM.ToString("N0"));
            sb.Append(" m");
        }

        if (!float.IsNaN(deepestM))
        {
            sb.Append("  |  Deepest ocean: ");
            sb.Append(deepestM.ToString("N0"));
            sb.Append(" m");
        }

        AppendBiomeBreakdown(state, sb);
        _summaryText.Text = sb.ToString();
    }

    private static void AppendBiomeBreakdown(WorldState state, System.Text.StringBuilder sb)
    {
        if (state.Biomes == null || state.LandMask == null)
        {
            return;
        }

        System.Collections.Generic.Dictionary<byte, int> counts = new System.Collections.Generic.Dictionary<byte, int>();
        int landCount = 0;
        for (int i = 0; i < state.Biomes.Length; i += 1)
        {
            if (!state.LandMask[i])
            {
                continue;
            }

            landCount += 1;
            byte b = state.Biomes[i];
            if (!counts.ContainsKey(b))
            {
                counts[b] = 0;
            }

            counts[b] += 1;
        }

        if (landCount == 0)
        {
            return;
        }

        sb.Append("\n\nBiomes (land):");
        byte[] order = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        foreach (byte b in order)
        {
            if (!counts.TryGetValue(b, out int ct))
            {
                continue;
            }

            double pct = 100.0 * ct / landCount;
            string name = GetBiomeName(b);
            sb.Append("\n  ");
            sb.Append(pct.ToString("F1"));
            sb.Append("%  ");
            sb.Append(name);
        }
    }

    private static string GetBiomeName(byte id)
    {
        switch (id)
        {
            case 0: return "Ocean";
            case 1: return "Ice / Snow";
            case 2: return "Tundra";
            case 3: return "Boreal (dry)";
            case 4: return "Boreal (moist)";
            case 5: return "Grassland / Desert";
            case 6: return "Temperate Forest";
            case 7: return "Temperate Rainforest";
            case 8: return "Subtropical Forest";
            case 9: return "Tropical Forest";
            case 10: return "Mountain";
            default: return "?";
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

        double radiusKm = 6371.0;
        if (_radiusSpinBox != null)
        {
            radiusKm = _radiusSpinBox.Value;
        }

        double axialTiltDeg = 23.44;
        if (_axialTiltSpinBox != null)
        {
            axialTiltDeg = _axialTiltSpinBox.Value;
        }

        double maxElevM = 8848.0;
        if (_maxElevSpinBox != null)
        {
            maxElevM = _maxElevSpinBox.Value;
        }

        double maxDepthM = 10994.0;
        if (_maxDepthSpinBox != null)
        {
            maxDepthM = _maxDepthSpinBox.Value;
        }

        int? targetContinents = null;
        if (_targetContSpinBox != null && _targetContSpinBox.Value >= 1)
        {
            targetContinents = (int)_targetContSpinBox.Value;
        }

        double mountainPct = 0.08;
        if (_mountainPctSpinBox != null)
        {
            mountainPct = _mountainPctSpinBox.Value / 100.0;
        }

        double terrainRoughness = 0.50;
        if (_roughnessSpinBox != null)
        {
            terrainRoughness = _roughnessSpinBox.Value / 100.0;
        }

        bool polarIce = true;
        if (_polarIceCheck != null)
        {
            polarIce = _polarIceCheck.ButtonPressed;
        }

        double avgLandTempC = 14.0;
        if (_avgTempSpinBox != null)
        {
            avgLandTempC = _avgTempSpinBox.Value;
        }

        double aridity = 0.50;
        if (_ariditySpinBox != null)
        {
            aridity = _ariditySpinBox.Value / 100.0;
        }

        double riverDensity = 0.50;
        if (_riverDensitySpinBox != null)
        {
            riverDensity = _riverDensitySpinBox.Value / 100.0;
        }

        return new WorldSpec
        {
            Seed = seed,
            RadiusKm = radiusKm,
            AxialTiltDeg = axialTiltDeg,
            MaxElevationM = maxElevM,
            MaxDepthM = maxDepthM,
            LandFraction = landFraction,
            TargetContinents = targetContinents,
            MountainPct = mountainPct,
            TerrainRoughness = terrainRoughness,
            PolarIce = polarIce,
            AvgLandTempC = avgLandTempC,
            Aridity = aridity,
            RiverDensity = riverDensity,
            Resolution = resolution,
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

    private void OnExpandMapPressed()
    {
        Texture2D? mapTexture = _globe?.GetMapTexture();
        if (mapTexture == null)
        {
            return;
        }

        Window window = new Window();
        window.Title = "Map (expand view)";
        window.Size = new Vector2I(900, 500);
        window.Unresizable = false;
        window.CloseRequested += () => window.QueueFree();

        MarginContainer margin = new MarginContainer();
        margin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        margin.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        window.AddChild(margin);

        TextureRect texRect = new TextureRect();
        texRect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        texRect.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        texRect.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        texRect.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        texRect.Texture = mapTexture;
        margin.AddChild(texRect);

        AddChild(window);
        window.PopupCentered(new Vector2I(900, 500));
    }

    private void OnBackPressed()
    {
        EmitSignal(SignalName.ReturnRequested);
    }
}
