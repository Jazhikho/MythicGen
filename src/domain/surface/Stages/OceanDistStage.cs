using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Computes distance to ocean (in cells) for land cells; used by temperature and precipitation.
/// </summary>
public static class OceanDistStage
{
    private const int MaxDist = 200;

    /// <summary>
    /// Runs the ocean_dist stage: fills state.OceanDist.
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

        bool[]? land = state.LandMask;
        if (land == null)
        {
            throw new InvalidOperationException("OceanDist stage requires LandMask.");
        }

        int w = state.W;
        int h = state.H;
        int count = state.CellCount;
        float[] dist = new float[count];

        for (int i = 0; i < count; i += 1)
        {
            dist[i] = land[i] ? float.MaxValue : 0f;
        }

        for (int iter = 0; iter < MaxDist; iter += 1)
        {
            bool changed = false;
            for (int y = 0; y < h; y += 1)
            {
                for (int x = 0; x < w; x += 1)
                {
                    int idx = y * w + x;
                    if (!land[idx])
                    {
                        continue;
                    }

                    float minNeighbor = float.MaxValue;
                    for (int dy = -1; dy <= 1; dy += 1)
                    {
                        for (int dx = -1; dx <= 1; dx += 1)
                        {
                            if (dx == 0 && dy == 0)
                            {
                                continue;
                            }

                            int ny = y + dy;
                            int nx = (x + dx + w) % w;
                            if (ny < 0 || ny >= h)
                            {
                                continue;
                            }

                            float nv = dist[ny * w + nx] + (float)Math.Sqrt(dx * dx + dy * dy);
                            if (nv < minNeighbor)
                            {
                                minNeighbor = nv;
                            }
                        }
                    }

                    if (minNeighbor < dist[idx])
                    {
                        dist[idx] = minNeighbor;
                        changed = true;
                    }
                }
            }

            if (!changed)
            {
                break;
            }
        }

        state.OceanDist = dist;
    }
}
