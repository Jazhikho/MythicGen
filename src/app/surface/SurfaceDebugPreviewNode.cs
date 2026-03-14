using System;
using Godot;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// 2D preview that displays the composited map texture from a package or texture set.
/// </summary>
public partial class SurfaceDebugPreviewNode : Control
{
    private TextureRect? _textureDisplay;
    private SurfaceTextureSet? _textureSet;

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
    /// Sets a pre-built texture set and shows the composited map.
    /// </summary>
    /// <param name="set">Texture set from SurfaceTextureBuilder.</param>
    public void SetTextureSet(SurfaceTextureSet set)
    {
        if (set == null)
        {
            throw new ArgumentNullException(nameof(set));
        }

        _textureSet = set;
        if (_textureDisplay != null)
        {
            _textureDisplay.Texture = set.MapTexture ?? set.HeightTexture;
        }
    }

    /// <summary>
    /// Gets whether a texture set is currently displayed.
    /// </summary>
    public bool HasTextureSet => _textureSet != null;

    /// <inheritdoc />
    public override void _Ready()
    {
        _textureDisplay = GetNodeOrNull<TextureRect>("VBox/TextureDisplay");
    }
}
