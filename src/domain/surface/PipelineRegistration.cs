using System.Collections.Generic;
using MythicWorldGen.Domain.Surface.Stages;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Registers the default world-generation stages with a pipeline (physical through build_surface_package).
/// </summary>
public static class PipelineRegistration
{
    /// <summary>
    /// Registers all stages in dependency order. The pipeline will topologically sort before run.
    /// </summary>
    public static void RegisterDefaultStages(SurfacePipeline pipeline)
    {
        if (pipeline == null)
        {
            throw new System.ArgumentNullException(nameof(pipeline));
        }

        pipeline.Register(new PipelineStage(
            "physical",
            new List<string>(),
            new List<string> { "circumference_km", "surface_area_km2" },
            PhysicalStage.Run));

        pipeline.Register(new PipelineStage(
            "grid",
            new List<string> { "circumference_km", "surface_area_km2" },
            new List<string> { "grid_w", "grid_h", "cell_km_x", "cell_km_y", "latitude" },
            GridStage.Run));

        pipeline.Register(new PipelineStage(
            "seeds",
            new List<string>(),
            new List<string> { "sub_seeds" },
            SeedsStage.Run));

        pipeline.Register(new PipelineStage(
            "heightmap",
            new List<string> { "grid_w", "grid_h", "sub_seeds" },
            new List<string> { "raw_heightmap" },
            HeightmapStage.Run));

        pipeline.Register(new PipelineStage(
            "calibrate_ocean",
            new List<string> { "raw_heightmap" },
            new List<string> { "sea_level", "land_mask", "heightmap", "elevation_m" },
            CalibrateOceanStage.Run));

        pipeline.Register(new PipelineStage(
            "ocean_dist",
            new List<string> { "land_mask" },
            new List<string> { "ocean_dist" },
            OceanDistStage.Run));

        pipeline.Register(new PipelineStage(
            "temperature",
            new List<string> { "latitude", "elevation_m", "land_mask", "ocean_dist" },
            new List<string> { "temperature" },
            TemperatureStage.Run));

        pipeline.Register(new PipelineStage(
            "wind",
            new List<string> { "latitude" },
            new List<string> { "wind_u", "wind_v" },
            WindStage.Run));

        pipeline.Register(new PipelineStage(
            "precipitation",
            new List<string> { "latitude", "elevation_m", "land_mask", "ocean_dist", "temperature", "wind_u", "wind_v" },
            new List<string> { "precipitation", "moisture" },
            PrecipitationStage.Run));

        pipeline.Register(new PipelineStage(
            "hydrology",
            new List<string> { "elevation_m", "land_mask" },
            new List<string> { "flow_dir", "flow_acc", "river_mask", "rivers" },
            HydrologyStage.Run));

        pipeline.Register(new PipelineStage(
            "biomes",
            new List<string> { "temperature", "moisture", "elevation_m", "land_mask" },
            new List<string> { "biomes" },
            BiomesStage.Run));

        pipeline.Register(new PipelineStage(
            "analyse",
            new List<string> { "land_mask", "elevation_m", "rivers" },
            new List<string> { "analysis_report" },
            AnalyseStage.Run));

        pipeline.Register(new PipelineStage(
            "build_surface_package",
            new List<string> { "heightmap", "biomes", "land_mask", "river_mask", "temperature", "moisture" },
            new List<string> { "surface_package" },
            BuildSurfacePackageStage.Run));
    }

    /// <summary>
    /// Creates a new pipeline with all default stages registered.
    /// </summary>
    public static SurfacePipeline CreateDefaultPipeline()
    {
        SurfacePipeline pipeline = new SurfacePipeline();
        RegisterDefaultStages(pipeline);
        return pipeline;
    }
}
