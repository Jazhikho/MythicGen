using System;
using System.Collections.Generic;
using Godot;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// 2D debug preview control that displays surface layers from a package or texture set.
/// </summary>
public partial class SurfaceDebugPreviewNode : Control
{
    private OptionButton? _layerPicker;
    private TextureRect? _textureDisplay;
    private SurfaceTextureSet? _textureSet;
    private readonly List<string> _layerNames = new List<string>();

    /// <summary>
    /// Sets the package and builds textures for display.
    /// </summary>
    /// <param name="package">Valid surface data package.</param>
    public void SetPackage(SurfaceDataPackage package)
    {
        if (package == null)
        {
            throw new ArgumentNullException(nameof(package));
        }

        SurfaceTextureSet set = SurfaceTextureBuilder.Build(package);
        SetTextureSet(set);
    }

    /// <summary>
    /// Sets a pre-built texture set for display.
    /// </summary>
    /// <param name="set">Texture set from SurfaceTextureBuilder.</param>
    public void SetTextureSet(SurfaceTextureSet set)
    {
        if (set == null)
        {
            throw new ArgumentNullException(nameof(set));
        }

        _textureSet = set;
        _layerNames.Clear();
        if (set.MapTexture != null)
        {
            _layerNames.Add("Map");
        }

        _layerNames.Add("Height");
        _layerNames.Add("SurfaceClass");
        _layerNames.Add("LiquidMask");
        if (set.RiverMaskTexture != null)
        {
            _layerNames.Add("RiverMask");
        }

        if (set.TemperatureTexture != null)
        {
            _layerNames.Add("Temperature");
        }

        if (set.MoistureTexture != null)
        {
            _layerNames.Add("Moisture");
        }

        RefreshLayerPicker();
        ShowLayer(0);
    }

    /// <summary>
    /// Gets whether a texture set is currently displayed.
    /// </summary>
    public bool HasTextureSet => _textureSet != null;

    /// <inheritdoc />
    public override void _Ready()
    {
        _layerPicker = GetNodeOrNull<OptionButton>("VBox/LayerPicker");
        _textureDisplay = GetNodeOrNull<TextureRect>("VBox/TextureDisplay");

        if (_layerPicker != null)
        {
            _layerPicker.ItemSelected += OnLayerSelected;
        }
    }

    private void RefreshLayerPicker()
    {
        if (_layerPicker == null)
        {
            return;
        }

        _layerPicker.Clear();
        for (int i = 0; i < _layerNames.Count; i += 1)
        {
            _layerPicker.AddItem(_layerNames[i]);
        }
    }

    private void ShowLayer(int index)
    {
        if (_textureSet == null || _textureDisplay == null || index < 0 || index >= _layerNames.Count)
        {
            return;
        }

        Texture2D? texture = GetTextureForLayer(index);
        _textureDisplay.Texture = texture;
    }

    private Texture2D? GetTextureForLayer(int index)
    {
        if (_textureSet == null)
        {
            return null;
        }

        string name = _layerNames[index];
        if (name == "Map" && _textureSet.MapTexture != null)
        {
            return _textureSet.MapTexture;
        }

        if (name == "Height")
        {
            return _textureSet.HeightTexture;
        }

        if (name == "SurfaceClass")
        {
            return _textureSet.SurfaceClassTexture;
        }

        if (name == "LiquidMask")
        {
            return _textureSet.LiquidMaskTexture;
        }

        if (name == "RiverMask" && _textureSet.RiverMaskTexture != null)
        {
            return _textureSet.RiverMaskTexture;
        }

        if (name == "Temperature" && _textureSet.TemperatureTexture != null)
        {
            return _textureSet.TemperatureTexture;
        }

        if (name == "Moisture" && _textureSet.MoistureTexture != null)
        {
            return _textureSet.MoistureTexture;
        }

        return null;
    }

    private void OnLayerSelected(long index)
    {
        ShowLayer((int)index);
    }
}
