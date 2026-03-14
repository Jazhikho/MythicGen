using System;
using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Feature detection: connected components for land and water; counts continents, islands, oceans, seas, lakes, mountains, rivers.
/// </summary>
public static class AnalyseStage
{
    private const float MountainElevM = 2000f;

    /// <summary>
    /// Runs the analyse stage: fills state.AnalysisReport.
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
        float[]? elev = state.ElevationM;

        if (land == null || elev == null)
        {
            throw new InvalidOperationException("Analyse stage requires LandMask, ElevationM.");
        }

        int w = state.W;
        int h = state.H;
        int count = state.CellCount;

        int[] landLabels = LabelComponents(land, w, h, isLand: true);
        int[] waterLabels = LabelComponents(land, w, h, isLand: false);

        Dictionary<int, int> landSizes = CountSizes(landLabels, count);
        Dictionary<int, int> waterSizes = CountSizes(waterLabels, count);

        int continents = 0;
        int majorIslands = 0;
        int minorIslands = 0;
        List<(int label, int size)> rankedLand = new List<(int label, int size)>();
        foreach (KeyValuePair<int, int> kv in landSizes)
        {
            if (kv.Key == 0)
            {
                continue;
            }

            rankedLand.Add((kv.Key, kv.Value));
            float pct = kv.Value / (float)count;
            if (pct >= 0.02f)
            {
                continents += 1;
            }
            else if (pct >= 0.002f)
            {
                majorIslands += 1;
            }
            else
            {
                minorIslands += 1;
            }
        }

        int oceans = 0;
        int seas = 0;
        int lakes = 0;
        foreach (KeyValuePair<int, int> kv in waterSizes)
        {
            if (kv.Key == 0)
            {
                continue;
            }

            bool touchesEdge = TouchesEdge(waterLabels, kv.Key, w, h);
            float pct = kv.Value / (float)count;
            if (!touchesEdge)
            {
                lakes += 1;
            }
            else if (pct >= 0.04f)
            {
                oceans += 1;
            }
            else if (pct >= 0.004f)
            {
                seas += 1;
            }
        }

        int mountainRanges = CountMountainRanges(elev, land, w, h);
        int majorRivers = state.Rivers?.Count ?? 0;

        SurfaceAnalysisReport report = new SurfaceAnalysisReport
        {
            ContinentCount = continents,
            MajorIslandCount = majorIslands,
            MinorIslandCount = minorIslands,
            OceanCount = oceans,
            SeaCount = seas,
            LakeCount = lakes,
            MountainRangeCount = mountainRanges,
            MajorRiverCount = majorRivers,
        };

        rankedLand.Sort((a, b) => b.size.CompareTo(a.size));
        int continentIndex = 1;
        int islandIndex = 1;
        foreach ((int label, int size) in rankedLand)
        {
            float pct = size / (float)count;
            if (pct < 0.002f)
            {
                continue;
            }

            (float centroidX, float centroidY) = ComputeCentroid(landLabels, label, w, h);
            bool isContinent = pct >= 0.02f;
            report.Regions.Add(new SurfaceRegionSummary
            {
                Id = isContinent ? $"C{continentIndex++}" : $"I{islandIndex++}",
                IsContinent = isContinent,
                CellCount = size,
                AreaFractionOfWorld = pct,
                CentroidX = centroidX,
                CentroidY = centroidY,
            });
        }

        state.AnalysisReport = report;
    }

    private static int[] LabelComponents(bool[] mask, int w, int h, bool isLand)
    {
        int count = w * h;
        int[] labels = new int[count];
        int nextLabel = 1;
        for (int i = 0; i < count; i += 1)
        {
            if (mask[i] != isLand)
            {
                continue;
            }

            if (labels[i] != 0)
            {
                continue;
            }

            FloodFill(mask, labels, w, h, i, nextLabel, isLand);
            nextLabel += 1;
        }

        return labels;
    }

    private static void FloodFill(bool[] mask, int[] labels, int w, int h, int start, int label, bool isLand)
    {
        Queue<int> queue = new Queue<int>();
        queue.Enqueue(start);
        labels[start] = label;

        while (queue.Count > 0)
        {
            int idx = queue.Dequeue();
            int y = idx / w;
            int x = idx % w;
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };
            for (int d = 0; d < 4; d += 1)
            {
                int nx = (x + dx[d] + w) % w;
                int ny = y + dy[d];
                if (ny < 0 || ny >= h)
                {
                    continue;
                }

                int nidx = ny * w + nx;
                if (mask[nidx] == isLand && labels[nidx] == 0)
                {
                    labels[nidx] = label;
                    queue.Enqueue(nidx);
                }
            }
        }
    }

    private static Dictionary<int, int> CountSizes(int[] labels, int count)
    {
        Dictionary<int, int> sizes = new Dictionary<int, int>();
        for (int i = 0; i < count; i += 1)
        {
            int L = labels[i];
            if (L == 0)
            {
                continue;
            }

            if (!sizes.ContainsKey(L))
            {
                sizes[L] = 0;
            }

            sizes[L] += 1;
        }

        return sizes;
    }

    private static int CountMountainRanges(float[] elev, bool[] land, int w, int h)
    {
        int count = w * h;
        bool[] mountain = new bool[count];
        for (int i = 0; i < count; i += 1)
        {
            mountain[i] = land[i] && elev[i] >= MountainElevM;
        }

        int[] labels = LabelComponents(mountain, w, h, isLand: true);
        HashSet<int> unique = new HashSet<int>();
        for (int i = 0; i < count; i += 1)
        {
            if (labels[i] > 0)
            {
                unique.Add(labels[i]);
            }
        }

        int ranges = 0;
        foreach (int label in unique)
        {
            int cells = 0;
            for (int i = 0; i < labels.Length; i += 1)
            {
                if (labels[i] == label)
                {
                    cells += 1;
                }
            }

            if (cells > 15)
            {
                ranges += 1;
            }
        }

        return ranges;
    }

    private static bool TouchesEdge(int[] labels, int label, int w, int h)
    {
        for (int x = 0; x < w; x += 1)
        {
            if (labels[x] == label || labels[((h - 1) * w) + x] == label)
            {
                return true;
            }
        }

        for (int y = 0; y < h; y += 1)
        {
            if (labels[y * w] == label || labels[(y * w) + (w - 1)] == label)
            {
                return true;
            }
        }

        return false;
    }

    private static (float centroidX, float centroidY) ComputeCentroid(int[] labels, int label, int w, int h)
    {
        double sumX = 0;
        double sumY = 0;
        double count = 0;
        for (int y = 0; y < h; y += 1)
        {
            for (int x = 0; x < w; x += 1)
            {
                if (labels[(y * w) + x] != label)
                {
                    continue;
                }

                sumX += x;
                sumY += y;
                count += 1;
            }
        }

        if (count <= 0)
        {
            return (0.5f, 0.5f);
        }

        return ((float)((sumX / count) / w), (float)((sumY / count) / h));
    }
}
