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

                float me = elev[idx];
                int bestDir = -1;
                float bestDrop = 0f;
                for (int d = 0; d < 8; d += 1)
                {
                    int nx = (x + Dx[d] + w) % w;
                    int ny = y + Dy[d];
                    if (ny < 0 || ny >= h)
                    {
                        continue;
                    }

                    int nidx = ny * w + nx;
                    float drop = me - elev[nidx];
                    if (drop > bestDrop)
                    {
                        bestDrop = drop;
                        bestDir = d;
                    }
                }

                flowDir[idx] = bestDir;
            }
        }

        int[] order = TopologicalOrder(flowDir, land, w, h);
        float[] flowAcc = new float[count];
        for (int i = 0; i < count; i += 1)
        {
            flowAcc[i] = land[i] ? 1f : 0f;
        }

        for (int i = order.Length - 1; i >= 0; i -= 1)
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

        double threshold = 50 + (1.0 - spec.RiverDensity) * 200;
        bool[] riverMask = new bool[count];
        for (int i = 0; i < count; i += 1)
        {
            riverMask[i] = land[i] && flowAcc[i] >= threshold;
        }

        List<List<int>> rivers = TraceRivers(flowDir, riverMask, flowAcc, w, h);

        state.FlowDir = flowDir;
        state.FlowAcc = flowAcc;
        state.RiverMask = riverMask;
        state.Rivers = rivers;
    }

    private static int[] TopologicalOrder(int[] flowDir, bool[] land, int w, int h)
    {
        int count = w * h;
        int[] order = new int[count];
        int[] inDeg = new int[count];
        for (int i = 0; i < count; i += 1)
        {
            inDeg[i] = 0;
        }

        int[] DxLocal = { 0, 1, 1, 1, 0, -1, -1, -1 };
        int[] DyLocal = { -1, -1, 0, 1, 1, 1, 0, -1 };
        for (int y = 0; y < h; y += 1)
        {
            for (int x = 0; x < w; x += 1)
            {
                int idx = y * w + x;
                int d = flowDir[idx];
                if (d >= 0)
                {
                    int nx = (x + DxLocal[d] + w) % w;
                    int ny = y + DyLocal[d];
                    if (ny >= 0 && ny < h)
                    {
                        inDeg[ny * w + nx] += 1;
                    }
                }
            }
        }

        Queue<int> queue = new Queue<int>();
        for (int i = 0; i < count; i += 1)
        {
            if (inDeg[i] == 0)
            {
                queue.Enqueue(i);
            }
        }

        int pos = 0;
        while (queue.Count > 0)
        {
            int idx = queue.Dequeue();
            order[pos++] = idx;
            int d = flowDir[idx];
            if (d >= 0)
            {
                int y = idx / w;
                int x = idx % w;
                int nx = (x + DxLocal[d] + w) % w;
                int ny = y + DyLocal[d];
                if (ny >= 0 && ny < h)
                {
                    int nidx = ny * w + nx;
                    inDeg[nidx] -= 1;
                    if (inDeg[nidx] == 0)
                    {
                        queue.Enqueue(nidx);
                    }
                }
            }
        }

        return order;
    }

    private static List<List<int>> TraceRivers(int[] flowDir, bool[] riverMask, float[] flowAcc, int w, int h)
    {
        List<List<int>> rivers = new List<List<int>>();
        bool[] used = new bool[flowDir.Length];
        for (int i = 0; i < used.Length; i += 1)
        {
            used[i] = false;
        }

        List<(int idx, float acc)> heads = new List<(int, float)>();
        for (int i = 0; i < riverMask.Length; i += 1)
        {
            if (riverMask[i])
            {
                heads.Add((i, flowAcc[i]));
            }
        }

        heads.Sort((a, b) => b.acc.CompareTo(a.acc));

        foreach ((int start, _) in heads)
        {
            if (used[start])
            {
                continue;
            }

            List<int> path = new List<int>();
            int idx = start;
            while (idx >= 0 && (riverMask[idx] || path.Count == 0))
            {
                if (used[idx])
                {
                    break;
                }

                path.Add(idx);
                used[idx] = true;
                int d = flowDir[idx];
                if (d < 0)
                {
                    break;
                }

                int y = idx / w;
                int x = idx % w;
                int nx = (x + Dx[d] + w) % w;
                int ny = y + Dy[d];
                idx = ny >= 0 && ny < h ? ny * w + nx : -1;
            }

            if (path.Count >= 3)
            {
                rivers.Add(path);
            }
        }

        return rivers;
    }
}
