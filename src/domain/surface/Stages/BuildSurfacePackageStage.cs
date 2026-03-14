using System;
using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Builds SurfaceDataPackage from WorldState for rendering (height, surface class, liquid, river, temp, moisture).
/// </summary>
public static class BuildSurfacePackageStage
{
    /// <summary>
    /// Runs the build_surface_package stage: sets state.SurfacePackage (or a dedicated output on state).
    /// </summary>
    /// <remarks>
    /// WorldState does not currently hold SurfaceDataPackage; this stage creates it and the pipeline
    /// runner or caller is responsible for exposing it. We add a SurfacePackage property to WorldState.
    /// </remarks>
    public static void Run(WorldSpec spec, WorldState state, SeededRng rng)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        if (state == null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        float[]? heightmap = state.Heightmap;
        byte[]? biomes = state.Biomes;
        bool[]? land = state.LandMask;
        bool[]? riverMask = state.RiverMask;
        float[]? temp = state.Temperature;
        float[]? moisture = state.Moisture;

        if (heightmap == null || biomes == null || land == null)
        {
            throw new InvalidOperationException("BuildSurfacePackage requires Heightmap, Biomes, LandMask.");
        }

        int count = state.CellCount;
        float[] heightLayer = new float[count];
        Array.Copy(heightmap, heightLayer, count);

        byte[] surfaceClassLayer = new byte[count];
        Array.Copy(biomes, surfaceClassLayer, count);

        float[] liquidLayer = new float[count];
        for (int i = 0; i < count; i += 1)
        {
            liquidLayer[i] = land[i] ? 0f : 1f;
        }

        float[] riverLayer = new float[count];
        if (riverMask != null)
        {
            for (int i = 0; i < count; i += 1)
            {
                riverLayer[i] = riverMask[i] ? 1f : 0f;
            }
        }

        float[]? tempLayer = null;
        if (temp != null)
        {
            tempLayer = new float[count];
            float tMin = float.MaxValue;
            float tMax = float.MinValue;
            for (int i = 0; i < count; i += 1)
            {
                if (temp[i] < tMin)
                {
                    tMin = temp[i];
                }

                if (temp[i] > tMax)
                {
                    tMax = temp[i];
                }
            }

            float tr = tMax - tMin;
            if (tr < 1e-6f)
            {
                tr = 1f;
            }

            for (int i = 0; i < count; i += 1)
            {
                tempLayer[i] = (temp[i] - tMin) / tr;
            }
        }

        float[]? moistureLayer = null;
        if (moisture != null)
        {
            moistureLayer = new float[count];
            Array.Copy(moisture, moistureLayer, count);
        }

        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "gen",
            Seed = spec.Seed,
            Width = state.W,
            Height = state.H,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = (float)state.SeaLevel,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        SurfacePalette palette = CreateDefaultBiomePalette();
        SurfaceDataPackage package = new SurfaceDataPackage(
            metadata,
            heightLayer,
            surfaceClassLayer,
            liquidLayer,
            riverMaskLayer: riverLayer,
            temperatureLayer: tempLayer,
            moistureLayer: moistureLayer,
            normalLayer: null,
            roughnessLayer: null,
            emissiveLayer: null,
            palette: palette);

        state.SurfacePackage = package;
    }

    private static SurfacePalette CreateDefaultBiomePalette()
    {
        Dictionary<byte, RgbColor> entries = new Dictionary<byte, RgbColor>
        {
            [0] = new RgbColor(0.2f, 0.4f, 0.7f),
            [1] = new RgbColor(0.95f, 0.95f, 1f),
            [2] = new RgbColor(0.5f, 0.55f, 0.5f),
            [3] = new RgbColor(0.6f, 0.5f, 0.35f),
            [4] = new RgbColor(0.2f, 0.45f, 0.25f),
            [5] = new RgbColor(0.75f, 0.65f, 0.4f),
            [6] = new RgbColor(0.35f, 0.55f, 0.3f),
            [7] = new RgbColor(0.25f, 0.5f, 0.25f),
            [8] = new RgbColor(0.5f, 0.6f, 0.35f),
            [9] = new RgbColor(0.2f, 0.5f, 0.2f),
            [10] = new RgbColor(0.5f, 0.5f, 0.55f),
        };
        return new SurfacePalette(entries);
    }
}
