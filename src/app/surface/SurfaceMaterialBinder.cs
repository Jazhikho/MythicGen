using Godot;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// Binds surface textures and metadata to a Godot ShaderMaterial.
/// </summary>
public static class SurfaceMaterialBinder
{
    private const string HeightTextureUniform = "height_texture";
    private const string SurfaceClassTextureUniform = "surface_class_texture";
    private const string LiquidMaskTextureUniform = "liquid_mask_texture";
    private const string RiverMaskTextureUniform = "river_mask_texture";
    private const string PaletteTextureUniform = "palette_texture";
    private const string SeaLevelUniform = "sea_level";
    private const string DisplacementStrengthUniform = "displacement_strength";
    private const string NormalTextureUniform = "normal_texture";
    private const string TemperatureTextureUniform = "temperature_texture";
    private const string SnowLineUniform = "snow_line";
    private const string RimStrengthUniform = "rim_strength";

    private static ImageTexture? _black1x1;

    /// <summary>
    /// Creates and configures a ShaderMaterial for the surface globe.
    /// </summary>
    /// <param name="textureSet">Texture set from SurfaceTextureBuilder.</param>
    /// <param name="metadata">Package metadata for uniforms.</param>
    /// <param name="profile">Render profile (Beauty, Debug, Analysis, Material).</param>
    /// <returns>A configured ShaderMaterial.</returns>
    public static ShaderMaterial CreateMaterialForProfile(
        SurfaceTextureSet textureSet,
        SurfaceMetadata metadata,
        RenderProfile profile)
    {
        if (profile == RenderProfile.Beauty)
        {
            return CreateMaterial(textureSet, metadata, "res://src/app/surface/SurfaceBeauty.gdshader");
        }

        if (profile == RenderProfile.Debug)
        {
            return CreateDebugMaterial(textureSet);
        }

        if (profile == RenderProfile.Analysis)
        {
            return CreateAnalysisMaterial(textureSet);
        }

        return CreateMaterial(textureSet, metadata, "res://src/app/surface/SurfacePlaceholder.gdshader");
    }

    private static ShaderMaterial CreateDebugMaterial(SurfaceTextureSet textureSet)
    {
        Shader? shader = GD.Load<Shader>("res://src/app/surface/SurfaceDebug.gdshader");
        if (shader == null)
        {
            throw new System.InvalidOperationException("Unable to load SurfaceDebug shader.");
        }

        ShaderMaterial material = new ShaderMaterial();
        material.Shader = shader;
        material.SetShaderParameter("height_texture", textureSet.HeightTexture);
        material.SetShaderParameter("liquid_mask_texture", textureSet.LiquidMaskTexture);
        material.SetShaderParameter("river_mask_texture", textureSet.RiverMaskTexture ?? GetBlack1x1());
        material.SetShaderParameter("debug_layer", 0);
        return material;
    }

    private static ShaderMaterial CreateAnalysisMaterial(SurfaceTextureSet textureSet)
    {
        Shader? shader = GD.Load<Shader>("res://src/app/surface/SurfaceAnalysis.gdshader");
        if (shader == null)
        {
            throw new System.InvalidOperationException("Unable to load SurfaceAnalysis shader.");
        }

        ShaderMaterial material = new ShaderMaterial();
        material.Shader = shader;
        material.SetShaderParameter("height_texture", textureSet.HeightTexture);
        material.SetShaderParameter("surface_class_texture", textureSet.SurfaceClassTexture);
        material.SetShaderParameter("liquid_mask_texture", textureSet.LiquidMaskTexture);
        material.SetShaderParameter("river_mask_texture", textureSet.RiverMaskTexture ?? GetBlack1x1());
        material.SetShaderParameter("temperature_texture", textureSet.TemperatureTexture ?? GetBlack1x1());
        material.SetShaderParameter("moisture_texture", textureSet.MoistureTexture ?? GetBlack1x1());
        material.SetShaderParameter("palette_texture", textureSet.PaletteTexture);
        material.SetShaderParameter("analysis_layer", 0);
        return material;
    }

    /// <summary>
    /// Creates and configures a ShaderMaterial for the surface globe (beauty mode).
    /// </summary>
    /// <param name="textureSet">Texture set from SurfaceTextureBuilder.</param>
    /// <param name="metadata">Package metadata for uniforms.</param>
    /// <param name="shaderPath">Path to the surface shader resource.</param>
    /// <returns>A configured ShaderMaterial.</returns>
    public static ShaderMaterial CreateMaterial(
        SurfaceTextureSet textureSet,
        SurfaceMetadata metadata,
        string shaderPath = "res://src/app/surface/SurfaceBeauty.gdshader")
    {
        if (textureSet == null)
        {
            throw new System.ArgumentNullException(nameof(textureSet));
        }

        if (metadata == null)
        {
            throw new System.ArgumentNullException(nameof(metadata));
        }

        Shader? shader = GD.Load<Shader>(shaderPath);
        if (shader == null)
        {
            throw new System.InvalidOperationException($"Unable to load shader: {shaderPath}");
        }

        ShaderMaterial material = new ShaderMaterial();
        material.Shader = shader;
        material.SetShaderParameter(HeightTextureUniform, textureSet.HeightTexture);
        material.SetShaderParameter(SurfaceClassTextureUniform, textureSet.SurfaceClassTexture);
        material.SetShaderParameter(LiquidMaskTextureUniform, textureSet.LiquidMaskTexture);
        material.SetShaderParameter(RiverMaskTextureUniform, textureSet.RiverMaskTexture ?? GetBlack1x1());
        material.SetShaderParameter(PaletteTextureUniform, textureSet.PaletteTexture);
        material.SetShaderParameter(NormalTextureUniform, textureSet.NormalTexture ?? GetFlatNormal1x1());
        material.SetShaderParameter(TemperatureTextureUniform, textureSet.TemperatureTexture ?? GetBlack1x1());
        material.SetShaderParameter(SeaLevelUniform, metadata.SeaLevelReference);
        material.SetShaderParameter(DisplacementStrengthUniform, 0.15f);
        material.SetShaderParameter(SnowLineUniform, 0.85f);
        material.SetShaderParameter(RimStrengthUniform, 0.4f);
        return material;
    }

    private static ImageTexture GetBlack1x1()
    {
        if (_black1x1 == null)
        {
            byte[] black = new byte[] { 0 };
            Image image = Image.CreateFromData(1, 1, false, Image.Format.R8, black);
            _black1x1 = ImageTexture.CreateFromImage(image);
        }

        return _black1x1;
    }

    private static ImageTexture? _flatNormal1x1;

    private static ImageTexture GetFlatNormal1x1()
    {
        if (_flatNormal1x1 == null)
        {
            byte[] rgb = new byte[] { 128, 128, 255 };
            Image image = Image.CreateFromData(1, 1, false, Image.Format.Rgb8, rgb);
            _flatNormal1x1 = ImageTexture.CreateFromImage(image);
        }

        return _flatNormal1x1;
    }
}
