using System.Text;
using System.Collections.Generic;
using Godot;
using MythicWorldGen.App.Surface;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Views;

/// <summary>
/// SurfaceView preview screen with parameter controls, 3D globe, atlas review, and a structured summary.
/// </summary>
public partial class SurfacePreview : Control
{
    [Signal]
    public delegate void ReturnRequestedEventHandler();

    private SurfaceGlobePreviewNode? _globe;
    private SurfaceAtlasPreviewNode? _atlasPreview;
    private TabContainer? _previewTabs;
    private OptionButton? _renderModeOption;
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
    private Label? _summaryText;

    public override void _Ready()
    {
        _globe = GetNodeOrNull<SurfaceGlobePreviewNode>("Root/Main/ContentPanel/Margin/ContentVBox/PreviewTabs/GlobeTab/Globe");
        _atlasPreview = GetNodeOrNull<SurfaceAtlasPreviewNode>("Root/Main/ContentPanel/Margin/ContentVBox/PreviewTabs/AtlasTab/Atlas");
        _previewTabs = GetNodeOrNull<TabContainer>("Root/Main/ContentPanel/Margin/ContentVBox/PreviewTabs");
        _renderModeOption = GetNodeOrNull<OptionButton>("Root/Main/ContentPanel/Margin/ContentVBox/Toolbar/RenderModeOption");
        _seedSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/SeedRow/SeedSpinBox");
        _resolutionOption = GetNodeOrNull<OptionButton>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/ResolutionRow/ResolutionOption");
        _landFractionSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/LandFractionRow/LandFractionSpinBox");
        _radiusSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/RadiusRow/RadiusSpinBox");
        _axialTiltSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/AxialTiltRow/AxialTiltSpinBox");
        _maxElevSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/MaxElevRow/MaxElevSpinBox");
        _maxDepthSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/MaxDepthRow/MaxDepthSpinBox");
        _targetContSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/TargetContRow/TargetContSpinBox");
        _mountainPctSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/MountainPctRow/MountainPctSpinBox");
        _roughnessSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/RoughnessRow/RoughnessSpinBox");
        _polarIceCheck = GetNodeOrNull<CheckBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/PolarIceRow/PolarIceCheck");
        _avgTempSpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/AvgTempRow/AvgTempSpinBox");
        _ariditySpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/AridityRow/AriditySpinBox");
        _riverDensitySpinBox = GetNodeOrNull<SpinBox>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/RiverDensityRow/RiverDensitySpinBox");
        _generateButton = GetNodeOrNull<Button>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/GenerateButton");
        _summaryText = GetNodeOrNull<Label>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/SummaryText");
        Button? expandMapButton = GetNodeOrNull<Button>("Root/Main/ContentPanel/Margin/ContentVBox/Toolbar/ExpandMapButton");
        Button? backButton = GetNodeOrNull<Button>("Root/Main/Sidebar/Margin/SidebarScroll/SidebarVBox/BackButton");

        ConfigureResolutionOptions();
        ConfigureRenderModeOptions();

        if (_renderModeOption != null)
        {
            _renderModeOption.ItemSelected += OnRenderModeSelected;
        }

        if (_generateButton != null)
        {
            _generateButton.Pressed += OnGeneratePressed;
        }

        if (expandMapButton != null)
        {
            expandMapButton.Pressed += OnExpandMapPressed;
        }

        if (backButton != null)
        {
            backButton.Pressed += OnBackPressed;
        }

        GenerateCurrentWorld();
    }

    private void ConfigureResolutionOptions()
    {
        if (_resolutionOption == null)
        {
            return;
        }

        _resolutionOption.Clear();
        _resolutionOption.AddItem("Low");
        _resolutionOption.AddItem("Medium");
        _resolutionOption.AddItem("High");
        _resolutionOption.AddItem("Ultra");
        _resolutionOption.Selected = 1;
    }

    private void ConfigureRenderModeOptions()
    {
        if (_renderModeOption == null)
        {
            return;
        }

        _renderModeOption.Clear();
        _renderModeOption.AddItem("Beauty");
        _renderModeOption.AddItem("Debug");
        _renderModeOption.AddItem("Analysis");
        _renderModeOption.Selected = 0;
    }

    private void OnGeneratePressed()
    {
        GenerateCurrentWorld();
    }

    private void GenerateCurrentWorld()
    {
        WorldSpec spec = BuildSpecFromUi();
        SurfacePipeline pipeline = PipelineRegistration.CreateDefaultPipeline();
        SeededRng rng = new SeededRng(spec.Seed);
        WorldState state = pipeline.Run(spec, rng);

        if (state.SurfacePackage == null)
        {
            return;
        }

        _globe?.SetPackage(state.SurfacePackage);
        _atlasPreview?.SetWorld(state);
        UpdateSummary(spec, state);
    }

    private void OnRenderModeSelected(long index)
    {
        if (_globe == null)
        {
            return;
        }

        _globe.CurrentProfile = index switch
        {
            1 => RenderProfile.Debug,
            2 => RenderProfile.Analysis,
            _ => RenderProfile.Beauty,
        };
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
            _summaryText.Text = "Generate a world to review continents, climate, rivers, and biome structure.";
            return;
        }

        int landCells = CountTrue(state.LandMask);
        double landPct = state.CellCount > 0 ? (100.0 * landCells / state.CellCount) : 0.0;
        double waterPct = 100.0 - landPct;
        float avgTempC = ComputeLandAverage(state.Temperature, state.LandMask);
        float avgPrecipMm = ComputeLandAverage(state.Precipitation, state.LandMask);
        (float highestM, float deepestM) = ComputeHeightExtremes(state.ElevationM, state.LandMask);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("OVERVIEW");
        sb.Append("Seed ");
        sb.Append(spec.Seed);
        sb.Append("  |  Radius ");
        sb.Append(spec.RadiusKm.ToString("N0"));
        sb.AppendLine(" km");
        sb.Append("Resolution ");
        sb.Append(spec.Resolution);
        sb.Append("  |  Grid ");
        sb.Append(state.W);
        sb.Append(" x ");
        sb.Append(state.H);
        sb.AppendLine();
        sb.Append("Land ");
        sb.Append(landPct.ToString("F1"));
        sb.Append("%  |  Water ");
        sb.Append(waterPct.ToString("F1"));
        sb.Append("%  |  Target ");
        sb.Append((spec.LandFraction * 100d).ToString("F1"));
        sb.AppendLine("% land");
        sb.Append("Continents ");
        sb.Append(report.ContinentCount);
        sb.Append("  |  Major islands ");
        sb.Append(report.MajorIslandCount);
        sb.Append("  |  Minor islands ");
        sb.Append(report.MinorIslandCount);
        sb.AppendLine();
        sb.Append("Oceans ");
        sb.Append(report.OceanCount);
        sb.Append("  |  Seas ");
        sb.Append(report.SeaCount);
        sb.Append("  |  Lakes ");
        sb.Append(report.LakeCount);
        sb.AppendLine();
        sb.Append("Mountain ranges ");
        sb.Append(report.MountainRangeCount);
        sb.Append("  |  Major rivers ");
        sb.Append(report.MajorRiverCount);
        sb.AppendLine();

        if (!float.IsNaN(avgTempC))
        {
            sb.Append("Avg land temp ");
            sb.Append(avgTempC.ToString("F1"));
            sb.Append(" C  |  Target ");
            sb.Append(spec.AvgLandTempC.ToString("F1"));
            sb.AppendLine(" C");
        }

        if (!float.IsNaN(avgPrecipMm))
        {
            sb.Append("Avg land precip ");
            sb.Append(avgPrecipMm.ToString("F0"));
            sb.AppendLine(" mm/yr");
        }

        if (!float.IsNaN(highestM))
        {
            sb.Append("Highest ");
            sb.Append(highestM.ToString("N0"));
            sb.Append(" m  |  Deepest ocean ");
            sb.Append(deepestM.ToString("N0"));
            sb.AppendLine(" m");
        }

        if (report.Regions.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("DETECTED REGIONS");
            foreach (SurfaceRegionSummary region in report.Regions)
            {
                sb.Append(region.Id);
                sb.Append("  ");
                sb.Append(region.AreaFractionOfWorld.ToString("P1"));
                sb.Append(" of world");
                if (region.IsContinent)
                {
                    sb.Append("  |  continent");
                }

                sb.AppendLine();
            }
        }

        AppendBiomeBreakdown(state, sb);
        _summaryText.Text = sb.ToString();
    }

    private static void AppendBiomeBreakdown(WorldState state, StringBuilder sb)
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
            byte biome = state.Biomes[i];
            if (!counts.ContainsKey(biome))
            {
                counts[biome] = 0;
            }

            counts[biome] += 1;
        }

        if (landCount == 0)
        {
            return;
        }

        List<(byte biome, int count)> ordered = new List<(byte biome, int count)>();
        foreach (System.Collections.Generic.KeyValuePair<byte, int> pair in counts)
        {
            ordered.Add((pair.Key, pair.Value));
        }

        ordered.Sort((a, b) => b.count.CompareTo(a.count));

        sb.AppendLine();
        sb.AppendLine("BIOME MIX");
        int shown = 0;
        foreach ((byte biome, int count) in ordered)
        {
            if (biome == 0)
            {
                continue;
            }

            double pct = 100.0 * count / landCount;
            sb.Append(pct.ToString("F1"));
            sb.Append("%  ");
            sb.AppendLine(SurfaceBiomeCatalog.GetName(biome));
            shown += 1;
            if (shown >= 8)
            {
                break;
            }
        }
    }

    private WorldSpec BuildSpecFromUi()
    {
        string resolution = "medium";
        if (_resolutionOption != null)
        {
            resolution = _resolutionOption.Selected switch
            {
                0 => "low",
                2 => "high",
                3 => "ultra",
                _ => "medium",
            };
        }

        int? targetContinents = null;
        if (_targetContSpinBox != null && _targetContSpinBox.Value >= 1)
        {
            targetContinents = (int)_targetContSpinBox.Value;
        }

        return new WorldSpec
        {
            Seed = _seedSpinBox != null ? (int)_seedSpinBox.Value : 42,
            RadiusKm = _radiusSpinBox?.Value ?? 6371d,
            AxialTiltDeg = _axialTiltSpinBox?.Value ?? 23.44d,
            MaxElevationM = _maxElevSpinBox?.Value ?? 8848d,
            MaxDepthM = _maxDepthSpinBox?.Value ?? 10994d,
            LandFraction = (_landFractionSpinBox?.Value ?? 30d) / 100d,
            TargetContinents = targetContinents,
            MountainPct = (_mountainPctSpinBox?.Value ?? 8d) / 100d,
            TerrainRoughness = (_roughnessSpinBox?.Value ?? 50d) / 100d,
            PolarIce = _polarIceCheck?.ButtonPressed ?? true,
            AvgLandTempC = _avgTempSpinBox?.Value ?? 14d,
            Aridity = (_ariditySpinBox?.Value ?? 50d) / 100d,
            RiverDensity = (_riverDensitySpinBox?.Value ?? 50d) / 100d,
            Resolution = resolution,
        };
    }

    private void OnExpandMapPressed()
    {
        Texture2D? texture = _previewTabs != null && _previewTabs.CurrentTab == 1
            ? _atlasPreview?.GetTerrainTexture()
            : _globe?.GetMapTexture() ?? _atlasPreview?.GetTerrainTexture();
        if (texture == null)
        {
            return;
        }

        Window window = new Window();
        window.Title = "Terrain review";
        window.Size = new Vector2I(1280, 720);
        window.Unresizable = false;
        window.CloseRequested += () => window.QueueFree();

        MarginContainer margin = new MarginContainer();
        margin.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        margin.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        window.AddChild(margin);

        TextureRect texRect = new TextureRect();
        texRect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        texRect.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        texRect.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        texRect.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        texRect.Texture = texture;
        margin.AddChild(texRect);

        AddChild(window);
        window.PopupCentered(new Vector2I(1280, 720));
    }

    private void OnBackPressed()
    {
        EmitSignal(SignalName.ReturnRequested);
    }

    private static int CountTrue(bool[]? mask)
    {
        if (mask == null)
        {
            return 0;
        }

        int count = 0;
        for (int i = 0; i < mask.Length; i += 1)
        {
            if (mask[i])
            {
                count += 1;
            }
        }

        return count;
    }

    private static float ComputeLandAverage(float[]? values, bool[]? landMask)
    {
        if (values == null || landMask == null)
        {
            return float.NaN;
        }

        double sum = 0;
        int count = 0;
        for (int i = 0; i < values.Length; i += 1)
        {
            if (!landMask[i])
            {
                continue;
            }

            sum += values[i];
            count += 1;
        }

        return count > 0 ? (float)(sum / count) : float.NaN;
    }

    private static (float highest, float deepest) ComputeHeightExtremes(float[]? values, bool[]? landMask)
    {
        if (values == null || landMask == null)
        {
            return (float.NaN, float.NaN);
        }

        float landMax = float.MinValue;
        float oceanMin = float.MaxValue;
        for (int i = 0; i < values.Length; i += 1)
        {
            if (landMask[i] && values[i] > landMax)
            {
                landMax = values[i];
            }

            if (!landMask[i] && values[i] < oceanMin)
            {
                oceanMin = values[i];
            }
        }

        return (
            landMax > float.MinValue ? landMax : float.NaN,
            oceanMin < float.MaxValue ? -oceanMin : float.NaN);
    }
}
