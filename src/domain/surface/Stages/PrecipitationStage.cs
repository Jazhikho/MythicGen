using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Precipitation sketch using latitude bands, coast distance, wind-orographic lift, and rain shadows.
/// </summary>
public static class PrecipitationStage
{
    /// <summary>
    /// Runs the precipitation stage: fills state.Precipitation and state.Moisture.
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

        float[]? lat = state.Latitude;
        float[]? elev = state.ElevationM;
        bool[]? land = state.LandMask;
        float[]? oceanDist = state.OceanDist;
        float[]? temp = state.Temperature;
        float[]? windU = state.WindU;
        float[]? windV = state.WindV;

        if (lat == null || elev == null || land == null || oceanDist == null || temp == null || windU == null || windV == null)
        {
            throw new InvalidOperationException("Precipitation stage requires Latitude, ElevationM, LandMask, OceanDist, Temperature, WindU, WindV.");
        }

        int width = state.W;
        int height = state.H;
        int count = state.CellCount;
        float[] precip = new float[count];
        float[] moisture = new float[count];
        float[] gradX = new float[count];
        float[] gradY = new float[count];
        float[] highMountains = new float[count];

        for (int y = 0; y < height; y += 1)
        {
            int yUp = Math.Max(0, y - 1);
            int yDown = Math.Min(height - 1, y + 1);
            for (int x = 0; x < width; x += 1)
            {
                int xLeft = (x - 1 + width) % width;
                int xRight = (x + 1) % width;
                int idx = (y * width) + x;
                gradX[idx] = (elev[(y * width) + xRight] - elev[(y * width) + xLeft]) * 0.5f;
                gradY[idx] = (elev[(yDown * width) + x] - elev[(yUp * width) + x]) * 0.5f;
                highMountains[idx] = land[idx] && elev[idx] > 2000f ? 1f : 0f;
            }
        }

        float[] shadow = BoxBlur(highMountains, width, height, 7);

        for (int i = 0; i < count; i += 1)
        {
            float absLat = Math.Abs(lat[i]);
            float equatorial = 2200f * MathF.Exp(-MathF.Pow(absLat / 12f, 2f));
            float stormTracks = 900f * MathF.Exp(-MathF.Pow((absLat - 50f) / 15f, 2f));
            float basePrecip = equatorial + stormTracks + 120f;
            float aridityScale = 1.4f - (0.8f * (float)spec.Aridity);
            float oceanFactor = 0.30f + (0.70f * MathF.Exp(-oceanDist[i] / 40f));
            float gradMagnitude = MathF.Sqrt((gradX[i] * gradX[i]) + (gradY[i] * gradY[i]) + 1f);
            float windMagnitude = MathF.Sqrt((windU[i] * windU[i]) + (windV[i] * windV[i]) + 0.001f);
            float lift = (windU[i] * gradX[i]) + (windV[i] * gradY[i]);
            float oro = 1f;
            if (land[i])
            {
                float scaledLift = (lift / (gradMagnitude * windMagnitude)) * (gradMagnitude / 500f);
                oro = 1f + (0.8f * Math.Clamp(scaledLift, -1f, 1f));
            }

            float shadowFactor = Math.Clamp(shadow[i] * 3f, 0f, 1f);
            precip[i] = Math.Clamp(basePrecip * oceanFactor * oro * (1f - (0.5f * shadowFactor)) * aridityScale, 0f, 5000f);
            if (!land[i])
            {
                precip[i] = basePrecip * 0.8f;
            }

            float pet = Math.Clamp(40f * (temp[i] + 10f), 100f, 3000f);
            moisture[i] = Math.Clamp(precip[i] / (pet + 1f), 0f, 2f) / 2f;
        }

        state.Precipitation = precip;
        state.Moisture = moisture;
    }

    private static float[] BoxBlur(float[] source, int width, int height, int radius)
    {
        float[] temp = new float[source.Length];
        float[] output = new float[source.Length];
        int diameter = (radius * 2) + 1;

        for (int y = 0; y < height; y += 1)
        {
            float sum = 0f;
            for (int dx = -radius; dx <= radius; dx += 1)
            {
                int x = (dx + width) % width;
                sum += source[(y * width) + x];
            }

            for (int x = 0; x < width; x += 1)
            {
                temp[(y * width) + x] = sum / diameter;
                int removeX = (x - radius + width) % width;
                int addX = (x + radius + 1) % width;
                sum += source[(y * width) + addX] - source[(y * width) + removeX];
            }
        }

        for (int x = 0; x < width; x += 1)
        {
            float sum = 0f;
            for (int dy = -radius; dy <= radius; dy += 1)
            {
                int y = Math.Clamp(dy, 0, height - 1);
                sum += temp[(y * width) + x];
            }

            for (int y = 0; y < height; y += 1)
            {
                output[(y * width) + x] = sum / diameter;
                int removeY = Math.Max(0, y - radius);
                int addY = Math.Min(height - 1, y + radius + 1);
                sum += temp[(addY * width) + x] - temp[(removeY * width) + x];
            }
        }

        return output;
    }
}
