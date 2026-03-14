namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Render mode for surface display.
/// </summary>
public enum RenderProfile
{
    /// <summary>
    /// User-facing presentation mode.
    /// </summary>
    Beauty,

    /// <summary>
    /// Semantic inspection overlays.
    /// </summary>
    Analysis,

    /// <summary>
    /// Technical verification output.
    /// </summary>
    Debug,

    /// <summary>
    /// Shader/material inspection.
    /// </summary>
    Material,
}
