using System;
using System.Collections.Generic;
using Godot;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// Atlas-style 2D review surface for terrain, climate, biomes, and detected regions.
/// </summary>
public partial class SurfaceAtlasPreviewNode : Control
{
    private TextureRect? _terrainTexture;
    private TextureRect? _temperatureTexture;
    private TextureRect? _precipitationTexture;
    private TextureRect? _biomeTexture;
    private TextureRect? _climateTexture;
    private TextureRect? _regionTexture;
    private Control? _regionOverlay;

    /// <summary>
    /// Gets whether the atlas currently has generated textures.
    /// </summary>
    public bool HasAtlas => _terrainTexture?.Texture != null;

    /// <summary>
    /// Gets the primary terrain texture for expanded viewing.
    /// </summary>
    public Texture2D? GetTerrainTexture() => _terrainTexture?.Texture;

    /// <inheritdoc />
    public override void _Ready()
    {
        BuildLayout();
    }

    /// <summary>
    /// Populates the atlas from a generated world state.
    /// </summary>
    public void SetWorld(WorldState state)
    {
        if (state == null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        if (state.SurfacePackage == null)
        {
            throw new InvalidOperationException("Surface atlas requires a generated SurfacePackage.");
        }

        SurfaceTextureSet textureSet = SurfaceTextureBuilder.Build(state.SurfacePackage);
        if (_terrainTexture != null)
        {
            _terrainTexture.Texture = textureSet.MapTexture ?? textureSet.HeightTexture;
        }

        if (_temperatureTexture != null)
        {
            _temperatureTexture.Texture = BuildTemperatureTexture(state);
        }

        if (_precipitationTexture != null)
        {
            _precipitationTexture.Texture = BuildPrecipitationTexture(state);
        }

        if (_biomeTexture != null)
        {
            _biomeTexture.Texture = BuildBiomeTexture(state);
        }

        if (_climateTexture != null)
        {
            _climateTexture.Texture = BuildClimateTexture(state);
        }

        if (_regionTexture != null)
        {
            _regionTexture.Texture = BuildRegionTexture(state);
        }

        UpdateRegionOverlay(state.AnalysisReport);
    }

    private void BuildLayout()
    {
        ScrollContainer scroll = new ScrollContainer();
        scroll.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        scroll.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
        AddChild(scroll);

        VBoxContainer root = new VBoxContainer();
        root.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        root.AddThemeConstantOverride("separation", 12);
        scroll.AddChild(root);

        GridContainer grid = new GridContainer();
        grid.Columns = 2;
        grid.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        grid.AddThemeConstantOverride("h_separation", 12);
        grid.AddThemeConstantOverride("v_separation", 12);
        root.AddChild(grid);

        _terrainTexture = AddPanel(grid, "Terrain & Rivers");
        _temperatureTexture = AddPanel(grid, "Temperature");
        _precipitationTexture = AddPanel(grid, "Precipitation (land)");
        _biomeTexture = AddPanel(grid, "Biomes");
        _climateTexture = AddPanel(grid, "Climate / Moisture");
        _regionTexture = AddPanel(grid, "Detected Regions", out _regionOverlay);
    }

    private static TextureRect AddPanel(Control parent, string title)
    {
        return AddPanel(parent, title, out _);
    }

    private static TextureRect AddPanel(Control parent, string title, out Control? overlay)
    {
        overlay = null;

        PanelContainer panel = new PanelContainer();
        panel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        panel.AddThemeStyleboxOverride("panel", CreatePanelStyle());
        parent.AddChild(panel);

        MarginContainer margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 10);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        VBoxContainer box = new VBoxContainer();
        box.AddThemeConstantOverride("separation", 8);
        margin.AddChild(box);

        Label label = new Label();
        label.Text = title;
        label.AddThemeFontSizeOverride("font_size", 16);
        box.AddChild(label);

        AspectRatioContainer aspect = new AspectRatioContainer();
        aspect.Ratio = 2f;
        aspect.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        aspect.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        box.AddChild(aspect);

        Control surface = new Control();
        surface.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        surface.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        aspect.AddChild(surface);

        TextureRect texture = new TextureRect();
        texture.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        texture.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        texture.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        texture.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        surface.AddChild(texture);

        overlay = new Control();
        overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        overlay.SetOffsetsPreset(Control.LayoutPreset.FullRect);
        overlay.MouseFilter = Control.MouseFilterEnum.Ignore;
        surface.AddChild(overlay);

        return texture;
    }

    private void UpdateRegionOverlay(SurfaceAnalysisReport? report)
    {
        if (_regionOverlay == null)
        {
            return;
        }

        foreach (Node child in _regionOverlay.GetChildren())
        {
            child.QueueFree();
        }

        if (report == null)
        {
            return;
        }

        foreach (SurfaceRegionSummary region in report.Regions)
        {
            Label label = new Label();
            label.Text = region.Id;
            label.MouseFilter = Control.MouseFilterEnum.Ignore;
            label.AddThemeFontSizeOverride("font_size", 14);
            label.AddThemeColorOverride("font_color", Colors.White);
            label.AddThemeColorOverride("font_outline_color", new Color(0f, 0f, 0f, 0.85f));
            label.AddThemeConstantOverride("outline_size", 4);
            label.AnchorLeft = region.CentroidX;
            label.AnchorRight = region.CentroidX;
            label.AnchorTop = region.CentroidY;
            label.AnchorBottom = region.CentroidY;
            label.OffsetLeft = -12f;
            label.OffsetRight = 12f;
            label.OffsetTop = -10f;
            label.OffsetBottom = 10f;
            _regionOverlay.AddChild(label);
        }
    }

    private static StyleBoxFlat CreatePanelStyle()
    {
        return new StyleBoxFlat
        {
            BgColor = new Color(0.08f, 0.11f, 0.15f, 1f),
            BorderColor = new Color(0.22f, 0.28f, 0.34f, 1f),
            BorderWidthLeft = 1,
            BorderWidthTop = 1,
            BorderWidthRight = 1,
            BorderWidthBottom = 1,
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8,
        };
    }

    private static ImageTexture BuildTemperatureTexture(WorldState state)
    {
        return BuildScalarTexture(
            state,
            state.Temperature,
            -65f,
            30f,
            new[]
            {
                (0f, new Color("0b2c66")),
                (0.22f, new Color("5aa2dc")),
                (0.45f, new Color("f7f2c6")),
                (0.7f, new Color("ff9b42")),
                (1f, new Color("b80d13")),
            },
            new Color("88b7dd"));
    }

    private static ImageTexture BuildPrecipitationTexture(WorldState state)
    {
        return BuildScalarTexture(
            state,
            state.Precipitation,
            0f,
            3000f,
            new[]
            {
                (0f, new Color("fff8d7")),
                (0.2f, new Color("dff1b0")),
                (0.45f, new Color("92cf75")),
                (0.7f, new Color("31a354")),
                (1f, new Color("005a32")),
            },
            new Color("fbf4cf"),
            landOnly: true);
    }

    private static ImageTexture BuildClimateTexture(WorldState state)
    {
        return BuildScalarTexture(
            state,
            state.Moisture,
            0f,
            1f,
            new[]
            {
                (0f, new Color("cfb87c")),
                (0.25f, new Color("cfd77a")),
                (0.5f, new Color("74b55a")),
                (0.75f, new Color("31854a")),
                (1f, new Color("0c5a3b")),
            },
            new Color("244d7e"));
    }

    private static ImageTexture BuildBiomeTexture(WorldState state)
    {
        int count = state.CellCount;
        byte[] rgb = new byte[count * 3];
        for (int i = 0; i < count; i += 1)
        {
            RgbColor color = new RgbColor(0.1f, 0.2f, 0.4f);
            if (state.Biomes != null)
            {
                SurfaceBiomeCatalog.TryGetColor(state.Biomes[i], out color);
            }

            int o = i * 3;
            rgb[o] = ToByte(color.R);
            rgb[o + 1] = ToByte(color.G);
            rgb[o + 2] = ToByte(color.B);
        }

        Image image = Image.CreateFromData(state.W, state.H, false, Image.Format.Rgb8, rgb);
        return ImageTexture.CreateFromImage(image);
    }

    private static ImageTexture BuildRegionTexture(WorldState state)
    {
        int[] labels = LabelLandRegions(state.LandMask, state.W, state.H);
        Dictionary<int, int> sizes = new Dictionary<int, int>();
        for (int i = 0; i < labels.Length; i += 1)
        {
            int label = labels[i];
            if (label == 0)
            {
                continue;
            }

            if (!sizes.ContainsKey(label))
            {
                sizes[label] = 0;
            }

            sizes[label] += 1;
        }

        List<(int label, int size)> ordered = new List<(int label, int size)>();
        foreach (KeyValuePair<int, int> kv in sizes)
        {
            ordered.Add((kv.Key, kv.Value));
        }

        ordered.Sort((a, b) => b.size.CompareTo(a.size));
        Color[] palette =
        {
            new Color("71c9b8"),
            new Color("9bb0da"),
            new Color("b8da77"),
            new Color("d2c38a"),
            new Color("caa6d8"),
        };

        Dictionary<int, Color> regionColors = new Dictionary<int, Color>();
        for (int i = 0; i < ordered.Count; i += 1)
        {
            regionColors[ordered[i].label] = palette[i % palette.Length];
        }

        byte[] rgb = new byte[state.CellCount * 3];
        for (int i = 0; i < state.CellCount; i += 1)
        {
            Color color = state.LandMask != null && state.LandMask[i]
                ? regionColors[labels[i]]
                : new Color("1f3565");
            int o = i * 3;
            rgb[o] = ToByte(color.R);
            rgb[o + 1] = ToByte(color.G);
            rgb[o + 2] = ToByte(color.B);
        }

        Image image = Image.CreateFromData(state.W, state.H, false, Image.Format.Rgb8, rgb);
        return ImageTexture.CreateFromImage(image);
    }

    private static ImageTexture BuildScalarTexture(
        WorldState state,
        float[]? values,
        float minValue,
        float maxValue,
        IReadOnlyList<(float position, Color color)> stops,
        Color oceanColor,
        bool landOnly = false)
    {
        byte[] rgb = new byte[state.CellCount * 3];
        for (int i = 0; i < state.CellCount; i += 1)
        {
            bool isLand = state.LandMask != null && state.LandMask[i];
            Color color;
            if (landOnly && !isLand)
            {
                color = oceanColor;
            }
            else if (values == null)
            {
                color = oceanColor;
            }
            else if (!isLand && !landOnly)
            {
                float depthBlend = Math.Clamp((Math.Abs(state.Latitude?[i] ?? 0f) / 90f) * 0.35f, 0f, 0.35f);
                color = oceanColor.Lerp(new Color("dce7ef"), depthBlend);
            }
            else
            {
                float t = Math.Clamp((values[i] - minValue) / Math.Max(maxValue - minValue, 0.001f), 0f, 1f);
                color = SampleGradient(stops, t);
            }

            int o = i * 3;
            rgb[o] = ToByte(color.R);
            rgb[o + 1] = ToByte(color.G);
            rgb[o + 2] = ToByte(color.B);
        }

        Image image = Image.CreateFromData(state.W, state.H, false, Image.Format.Rgb8, rgb);
        return ImageTexture.CreateFromImage(image);
    }

    private static Color SampleGradient(IReadOnlyList<(float position, Color color)> stops, float t)
    {
        if (stops.Count == 0)
        {
            return Colors.Black;
        }

        if (t <= stops[0].position)
        {
            return stops[0].color;
        }

        for (int i = 1; i < stops.Count; i += 1)
        {
            if (t <= stops[i].position)
            {
                (float startPos, Color startColor) = stops[i - 1];
                (float endPos, Color endColor) = stops[i];
                float range = Math.Max(endPos - startPos, 0.001f);
                float mix = (t - startPos) / range;
                return startColor.Lerp(endColor, mix);
            }
        }

        return stops[stops.Count - 1].color;
    }

    private static int[] LabelLandRegions(bool[]? landMask, int width, int height)
    {
        int[] labels = new int[width * height];
        if (landMask == null)
        {
            return labels;
        }

        int nextLabel = 1;
        for (int i = 0; i < landMask.Length; i += 1)
        {
            if (!landMask[i] || labels[i] != 0)
            {
                continue;
            }

            Queue<int> queue = new Queue<int>();
            queue.Enqueue(i);
            labels[i] = nextLabel;
            while (queue.Count > 0)
            {
                int idx = queue.Dequeue();
                int y = idx / width;
                int x = idx % width;
                Enqueue(x - 1, y);
                Enqueue(x + 1, y);
                Enqueue(x, y - 1);
                Enqueue(x, y + 1);
            }

            nextLabel += 1;

            void Enqueue(int nx, int ny)
            {
                if (ny < 0 || ny >= height)
                {
                    return;
                }

                int wrappedX = (nx + width) % width;
                int nidx = (ny * width) + wrappedX;
                if (!landMask[nidx] || labels[nidx] != 0)
                {
                    return;
                }

                labels[nidx] = nextLabel;
                queue.Enqueue(nidx);
            }
        }

        return labels;
    }

    private static byte ToByte(float value)
    {
        return (byte)(Math.Clamp(value, 0f, 1f) * 255f);
    }
}
