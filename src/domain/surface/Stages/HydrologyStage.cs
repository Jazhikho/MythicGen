using System;
using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// D8 flow direction, flow accumulation, river threshold, and river tracing.
/// </summary>
public static class HydrologyStage
{
    private static readonly int[] Dx = { 0, 1, 1, 1, 0, -1, -1, -1 };
    private static readonly int[] Dy = { -1, -1, 0, 1, 1, 1, 0, -1 };
    private static readonly float[] Dist = { 1f, 1.4142135f, 1f, 1.4142135f, 1f, 1.4142135f, 1f, 1.4142135f };

    /// <summary>
    /// Runs the hydrology stage: fills state.FlowDir, FlowAcc, RiverMask, Rivers.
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

        float[]? elev = state.ElevationM;
        bool[]? land = state.LandMask;

        if (elev == null || land == null)
        {
            throw new InvalidOperationException("Hydrology stage requires ElevationM, LandMask.");
        }

        int w = state.W;
        int h = state.H;
        int count = state.CellCount;

        float[] noisyElevation = new float[count];
        for (int i = 0; i < count; i += 1)
        {
            noisyElevation[i] = land[i] ? elev[i] + (float)(rng.NextDouble() * 0.1) : -99999f;
        }

        int[] flowDir = new int[count];
        for (int i = 0; i < count; i += 1)
        {
            flowDir[i] = -1;
        }

        for (int y = 0; y < h; y += 1)
        {
            for (int x = 0; x < w; x += 1)
            {
                int idx = y * w + x;
                if (!land[idx])
                {
                    continue;
                }

                float me = noisyElevation[idx];
                int bestDir = -1;
                float bestSlope = 0f;
                for (int d = 0; d < 8; d += 1)
                {
                    int nx = (x + Dx[d] + w) % w;
                    int ny = y + Dy[d];
                    if (ny < 0 || ny >= h)
                    {
                        continue;
                    }

                    int nidx = ny * w + nx;
                    float slope = (me - noisyElevation[nidx]) / Dist[d];
                    if (slope > bestSlope)
                    {
                        bestSlope = slope;
                        bestDir = d;
                    }
                }

                flowDir[idx] = bestDir;
            }
        }

        List<int> order = BuildElevationOrder(noisyElevation, land);
        float[] flowAcc = new float[count];
        for (int i = 0; i < count; i += 1)
        {
            flowAcc[i] = land[i] ? 1f : 0f;
        }

        for (int i = 0; i < order.Count; i += 1)
        {
            int idx = order[i];
            int d = flowDir[idx];
            if (d >= 0)
            {
                int y = idx / w;
                int x = idx % w;
                int nx = (x + Dx[d] + w) % w;
                int ny = y + Dy[d];
                if (ny >= 0 && ny < h)
                {
                    flowAcc[ny * w + nx] += flowAcc[idx];
                }
            }
        }

        double threshold = (0.003 - (0.002 * spec.RiverDensity)) * CountLandCells(land);
        bool[] riverMask = new bool[count];
        for (int i = 0; i < count; i += 1)
        {
            riverMask[i] = land[i] && flowAcc[i] >= threshold;
        }

        List<List<int>> rivers = TraceRivers(flowDir, riverMask, flowAcc, land, w, h);

        state.FlowDir = flowDir;
        state.FlowAcc = flowAcc;
        state.RiverMask = riverMask;
        state.Rivers = rivers;
    }

    private static int CountLandCells(bool[] land)
    {
        int total = 0;
        for (int i = 0; i < land.Length; i += 1)
        {
            if (land[i])
            {
                total += 1;
            }
        }

        return total;
    }

    private static List<int> BuildElevationOrder(float[] elevation, bool[] land)
    {
        List<int> indices = new List<int>();
        for (int i = 0; i < elevation.Length; i += 1)
        {
            if (land[i])
            {
                indices.Add(i);
            }
        }

        indices.Sort((a, b) => elevation[b].CompareTo(elevation[a]));
        return indices;
    }

    private static List<List<int>> TraceRivers(int[] flowDir, bool[] riverMask, float[] flowAcc, bool[] land, int w, int h)
    {
        List<List<int>> rivers = new List<List<int>>();
        HashSet<int> traced = new HashSet<int>();

        List<(int idx, float acc)> mouths = new List<(int, float)>();
        for (int i = 0; i < riverMask.Length; i += 1)
        {
            if (riverMask[i] && IsAdjacentToOcean(i, land, w, h))
            {
                mouths.Add((i, flowAcc[i]));
            }
        }

        mouths.Sort((a, b) => b.acc.CompareTo(a.acc));

        foreach ((int start, _) in mouths)
        {
            if (traced.Contains(start))
            {
                continue;
            }

            List<int> path = new List<int>();
            HashSet<int> visited = new HashSet<int>();
            int current = start;
            path.Add(current);
            visited.Add(current);

            while (true)
            {
                int next = -1;
                float nextAcc = 0f;
                int currentY = current / w;
                int currentX = current % w;
                for (int d = 0; d < 8; d += 1)
                {
                    int ny = currentY + Dy[d];
                    if (ny < 0 || ny >= h)
                    {
                        continue;
                    }

                    int nx = (currentX + Dx[d] + w) % w;
                    int neighbor = (ny * w) + nx;
                    if (!riverMask[neighbor] || visited.Contains(neighbor) || traced.Contains(neighbor))
                    {
                        continue;
                    }

                    int flow = flowDir[neighbor];
                    if (flow < 0)
                    {
                        continue;
                    }

                    int downstreamX = (nx + Dx[flow] + w) % w;
                    int downstreamY = ny + Dy[flow];
                    if (downstreamY == currentY && downstreamX == currentX && flowAcc[neighbor] > nextAcc)
                    {
                        nextAcc = flowAcc[neighbor];
                        next = neighbor;
                    }
                }

                if (next < 0)
                {
                    break;
                }

                current = next;
                visited.Add(current);
                path.Add(current);
            }

            if (path.Count >= 5)
            {
                path.Reverse();
                rivers.Add(path);
                foreach (int idx in path)
                {
                    traced.Add(idx);
                }
            }

            if (rivers.Count >= 30)
            {
                break;
            }
        }

        return rivers;
    }

    private static bool IsAdjacentToOcean(int index, bool[] land, int w, int h)
    {
        int y = index / w;
        int x = index % w;
        for (int d = 0; d < 8; d += 1)
        {
            int ny = y + Dy[d];
            if (ny < 0 || ny >= h)
            {
                return true;
            }

            int nx = (x + Dx[d] + w) % w;
            if (!land[(ny * w) + nx])
            {
                return true;
            }
        }

        return false;
    }
}
