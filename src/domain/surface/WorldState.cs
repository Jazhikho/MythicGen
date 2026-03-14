using System;
using System.Collections.Generic;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Mutable accumulator filled by the pipeline. Holds grid, sub-seeds, and
/// raster arrays (latitude, heightmap, land mask, elevation, temperature, etc.).
/// Engine-agnostic; no Godot types.
/// </summary>
public sealed class WorldState
{
    /// <summary>
    /// Gets or sets the circumference in km.
    /// </summary>
    public double CircumferenceKm { get; set; }

    /// <summary>
    /// Gets or sets the surface area in km².
    /// </summary>
    public double SurfaceAreaKm2 { get; set; }

    /// <summary>
    /// Gets or sets the grid width (pixels).
    /// </summary>
    public int W { get; set; }

    /// <summary>
    /// Gets or sets the grid height (pixels).
    /// </summary>
    public int H { get; set; }

    /// <summary>
    /// Gets or sets the cell width in km.
    /// </summary>
    public double CellKmX { get; set; }

    /// <summary>
    /// Gets or sets the cell height in km.
    /// </summary>
    public double CellKmY { get; set; }

    /// <summary>
    /// Gets or sets the cell area in km².
    /// </summary>
    public double CellArea { get; set; }

    /// <summary>
    /// Gets or sets the sub-seeds dictionary (stage name -> seed).
    /// </summary>
    public Dictionary<string, int> SubSeeds { get; set; } = new Dictionary<string, int>();

    /// <summary>
    /// Gets or sets the latitude array (H x W), degrees.
    /// </summary>
    public float[]? Latitude { get; set; }

    /// <summary>
    /// Gets or sets the raw heightmap (0–1) before sea-level calibration.
    /// </summary>
    public float[]? RawHeightmap { get; set; }

    /// <summary>
    /// Gets or sets the sea level (0–1) used for land/water split.
    /// </summary>
    public double SeaLevel { get; set; }

    /// <summary>
    /// Gets or sets the calibrated heightmap (0–1).
    /// </summary>
    public float[]? Heightmap { get; set; }

    /// <summary>
    /// Gets or sets the land mask (true = land).
    /// </summary>
    public bool[]? LandMask { get; set; }

    /// <summary>
    /// Gets or sets the elevation in metres (positive land, negative ocean).
    /// </summary>
    public float[]? ElevationM { get; set; }

    /// <summary>
    /// Gets or sets the temperature field (Celsius).
    /// </summary>
    public float[]? Temperature { get; set; }

    /// <summary>
    /// Gets or sets the wind U component.
    /// </summary>
    public float[]? WindU { get; set; }

    /// <summary>
    /// Gets or sets the wind V component.
    /// </summary>
    public float[]? WindV { get; set; }

    /// <summary>
    /// Gets or sets the distance to ocean (cells).
    /// </summary>
    public float[]? OceanDist { get; set; }

    /// <summary>
    /// Gets or sets the precipitation (e.g. mm/yr).
    /// </summary>
    public float[]? Precipitation { get; set; }

    /// <summary>
    /// Gets or sets the moisture index (0–1).
    /// </summary>
    public float[]? Moisture { get; set; }

    /// <summary>
    /// Gets or sets the flow direction (0–7 or -1 for sink).
    /// </summary>
    public int[]? FlowDir { get; set; }

    /// <summary>
    /// Gets or sets the flow accumulation.
    /// </summary>
    public float[]? FlowAcc { get; set; }

    /// <summary>
    /// Gets or sets the river mask (true = river cell).
    /// </summary>
    public bool[]? RiverMask { get; set; }

    /// <summary>
    /// Gets or sets the list of river paths (each path is a list of (y, x) or linear indices).
    /// </summary>
    public List<List<int>> Rivers { get; set; } = new List<List<int>>();

    /// <summary>
    /// Gets or sets the biome IDs per cell (byte).
    /// </summary>
    public byte[]? Biomes { get; set; }

    /// <summary>
    /// Gets or sets the optional analysis report (continents, islands, etc.).
    /// </summary>
    public SurfaceAnalysisReport? AnalysisReport { get; set; }

    /// <summary>
    /// Gets or sets the render-ready surface package produced by build_surface_package stage.
    /// </summary>
    public SurfaceDataPackage? SurfacePackage { get; set; }

    /// <summary>
    /// Gets the number of cells (W * H).
    /// </summary>
    public int CellCount => W * H;
}

/// <summary>
/// Structured output from the analyse stage (feature detection).
/// </summary>
public sealed class SurfaceAnalysisReport
{
    /// <summary>
    /// Gets or sets the number of continents (large landmasses).
    /// </summary>
    public int ContinentCount { get; set; }

    /// <summary>
    /// Gets or sets the number of major islands.
    /// </summary>
    public int MajorIslandCount { get; set; }

    /// <summary>
    /// Gets or sets the number of minor islands/specks.
    /// </summary>
    public int MinorIslandCount { get; set; }

    /// <summary>
    /// Gets or sets the number of ocean bodies.
    /// </summary>
    public int OceanCount { get; set; }

    /// <summary>
    /// Gets or sets the number of seas.
    /// </summary>
    public int SeaCount { get; set; }

    /// <summary>
    /// Gets or sets the number of lakes.
    /// </summary>
    public int LakeCount { get; set; }

    /// <summary>
    /// Gets or sets the number of mountain ranges.
    /// </summary>
    public int MountainRangeCount { get; set; }

    /// <summary>
    /// Gets or sets the number of major rivers traced.
    /// </summary>
    public int MajorRiverCount { get; set; }

    /// <summary>
    /// Gets the detected major land regions for atlas overlays and summaries.
    /// </summary>
    public List<SurfaceRegionSummary> Regions { get; } = new List<SurfaceRegionSummary>();
}

/// <summary>
/// Describes a detected land region such as a continent or major island.
/// </summary>
public sealed class SurfaceRegionSummary
{
    /// <summary>
    /// Gets or sets the stable short label shown on region overlays.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether the region is a continent-sized landmass.
    /// </summary>
    public bool IsContinent { get; set; }

    /// <summary>
    /// Gets or sets the number of cells in the region.
    /// </summary>
    public int CellCount { get; set; }

    /// <summary>
    /// Gets or sets the world area fraction covered by the region.
    /// </summary>
    public float AreaFractionOfWorld { get; set; }

    /// <summary>
    /// Gets or sets the normalized centroid x coordinate for overlays.
    /// </summary>
    public float CentroidX { get; set; }

    /// <summary>
    /// Gets or sets the normalized centroid y coordinate for overlays.
    /// </summary>
    public float CentroidY { get; set; }
}
