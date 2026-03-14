using System;
using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// One step in the pipeline. DependsOn and Provides form the edges of the DAG.
/// </summary>
public sealed class PipelineStage
{
    /// <summary>
    /// Gets the stage name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the list of product names this stage depends on.
    /// </summary>
    public IReadOnlyList<string> DependsOn { get; }

    /// <summary>
    /// Gets the list of product names this stage provides.
    /// </summary>
    public IReadOnlyList<string> Provides { get; }

    /// <summary>
    /// Gets the stage action: (spec, state, rng) -> void.
    /// </summary>
    public Action<WorldSpec, WorldState, SeededRng> Action { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="PipelineStage"/> class.
    /// </summary>
    public PipelineStage(
        string name,
        IReadOnlyList<string> dependsOn,
        IReadOnlyList<string> provides,
        Action<WorldSpec, WorldState, SeededRng> action)
    {
        Name = name ?? string.Empty;
        DependsOn = dependsOn ?? new List<string>();
        Provides = provides ?? new List<string>();
        Action = action ?? throw new ArgumentNullException(nameof(action));
    }
}
