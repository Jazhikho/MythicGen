using System;
using Godot;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// 3D globe preview node that displays a SurfaceDataPackage on a sphere mesh.
/// </summary>
public partial class SurfaceGlobePreviewNode : SubViewportContainer
{
    private SubViewport? _viewport;
    private Node3D? _globePivot;
    private MeshInstance3D? _meshInstance;
    private Camera3D? _camera;
    private DirectionalLight3D? _light;
    private SurfaceTextureSet? _textureSet;
    private SurfaceMetadata? _metadata;
    private RenderProfile _currentProfile = RenderProfile.Beauty;

    private bool _dragging;
    private float _rotateY;
    private float _rotateX;
    private const float RotateSpeed = 0.004f;

    /// <summary>
    /// Gets or sets the current render profile.
    /// </summary>
    public RenderProfile CurrentProfile
    {
        get => _currentProfile;
        set
        {
            _currentProfile = value;
            ApplyMaterial();
        }
    }

    /// <summary>
    /// Sets the package and builds textures for the globe.
    /// </summary>
    /// <param name="package">Valid surface data package.</param>
    public void SetPackage(SurfaceDataPackage package)
    {
        if (package == null)
        {
            throw new ArgumentNullException(nameof(package));
        }

        SurfaceValidationResult validation = SurfaceValidator.Validate(package);
        if (!validation.IsValid)
        {
            throw new InvalidOperationException($"Package validation failed: {validation.Issues[0].Message}");
        }

        _textureSet = SurfaceTextureBuilder.Build(package);
        _metadata = package.Metadata;
        ApplyMaterial();
    }

    /// <summary>
    /// Sets a pre-built texture set for the globe.
    /// </summary>
    /// <param name="textureSet">Texture set from SurfaceTextureBuilder.</param>
    /// <param name="metadata">Package metadata for uniforms.</param>
    public void SetTextureSet(SurfaceTextureSet textureSet, SurfaceMetadata metadata)
    {
        if (textureSet == null)
        {
            throw new ArgumentNullException(nameof(textureSet));
        }

        if (metadata == null)
        {
            throw new ArgumentNullException(nameof(metadata));
        }

        _textureSet = textureSet;
        _metadata = metadata;
        ApplyMaterial();
    }

    /// <summary>
    /// Gets whether a texture set is currently applied.
    /// </summary>
    public bool HasTextureSet => _textureSet != null;

    /// <summary>
    /// Gets the composited map texture for expansion/fullscreen view, or null if none.
    /// </summary>
    public Texture2D? GetMapTexture() => _textureSet?.MapTexture;

    /// <inheritdoc />
    public override void _Ready()
    {
        _viewport = GetNodeOrNull<SubViewport>("SubViewport");
        if (_viewport != null)
        {
            _globePivot = _viewport.GetNodeOrNull<Node3D>("GlobePivot");
            _meshInstance = _viewport.GetNodeOrNull<MeshInstance3D>("GlobePivot/Globe");
            _camera = _viewport.GetNodeOrNull<Camera3D>("Camera3D");
            _light = _viewport.GetNodeOrNull<DirectionalLight3D>("DirectionalLight3D");
        }

        GuiInput += OnGuiInput;
    }

    private void OnGuiInput(InputEvent ev)
    {
        if (ev is InputEventMouseButton mb)
        {
            if (mb.ButtonIndex == MouseButton.Left)
            {
                _dragging = mb.Pressed;
            }
        }

        if (ev is InputEventMouseMotion mm && _dragging && _globePivot != null)
        {
            _rotateY -= mm.Relative.X * RotateSpeed;
            _rotateX -= mm.Relative.Y * RotateSpeed;
            _rotateX = Math.Clamp(_rotateX, -1.2f, 1.2f);
            _globePivot.Rotation = new Vector3(_rotateX, _rotateY, 0f);
        }
    }

    private void ApplyMaterial()
    {
        if (_meshInstance == null || _textureSet == null)
        {
            return;
        }

        ShaderMaterial material = _metadata != null
            ? SurfaceMaterialBinder.CreateMaterialForProfile(_textureSet, _metadata, _currentProfile)
            : SurfaceMaterialBinder.CreateMaterialForProfile(_textureSet, CreateDefaultMetadata(), _currentProfile);
        _meshInstance.MaterialOverride = material;
    }

    private static SurfaceMetadata CreateDefaultMetadata()
    {
        return new SurfaceMetadata { SeaLevelReference = 0.5f };
    }
}
