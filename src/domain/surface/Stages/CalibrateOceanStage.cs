using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Binary-search sea level to hit target land fraction; sets land mask, heightmap, elevation_m.
/// </summary>
public static class CalibrateOceanStage
{
    private const int MaxIterations = 50;
    private const double LandFractionTolerance = 0.002;

    /// <summary>
    /// Runs the calibrate_ocean stage: sets state.SeaLevel, LandMask, Heightmap, ElevationM.
    /// </summary>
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

        float[]? raw = state.RawHeightmap;
        if (raw == null || raw.Length != state.CellCount)
        {
            throw new InvalidOperationException("CalibrateOcean requires RawHeightmap from heightmap stage.");
        }

        double targetLand = spec.LandFraction;
        double lo = 0.0;
        double hi = 1.0;
        double seaLevel = 0.5;

        for (int iter = 0; iter < MaxIterations; iter += 1)
        {
            seaLevel = (lo + hi) * 0.5;
            int landCount = 0;
            for (int i = 0; i < raw.Length; i += 1)
            {
                if (raw[i] > seaLevel)
                {
                    landCount += 1;
                }
            }

            double actualLand = (double)landCount / raw.Length;
            if (Math.Abs(actualLand - targetLand) < LandFractionTolerance)
            {
                break;
            }

            if (actualLand > targetLand)
            {
                lo = seaLevel;
            }
            else
            {
                hi = seaLevel;
            }
        }

        state.SeaLevel = seaLevel;
        int count = state.CellCount;
        state.LandMask = new bool[count];
        state.Heightmap = new float[count];
        state.ElevationM = new float[count];

        for (int i = 0; i < count; i += 1)
        {
            state.LandMask[i] = raw[i] > seaLevel;
            state.Heightmap[i] = raw[i];
            float norm = (float)((raw[i] - seaLevel) / (1.0 - seaLevel));
            if (state.LandMask[i])
            {
                state.ElevationM[i] = (float)(spec.MaxElevationM * norm);
            }
            else
            {
                float below = (float)((seaLevel - raw[i]) / seaLevel);
                state.ElevationM[i] = (float)(-spec.MaxDepthM * below);
            }
        }
    }
}
