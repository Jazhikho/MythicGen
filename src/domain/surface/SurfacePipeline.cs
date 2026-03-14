using System;
using System.Collections.Generic;
using System.Linq;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Constraint-driven, dependency-ordered pipeline. Topologically sorts stages
/// and runs them in order; each stage receives (spec, state, rng) and mutates state.
/// </summary>
public sealed class SurfacePipeline
{
    private readonly List<PipelineStage> _stages = new List<PipelineStage>();
    private IReadOnlyList<string>? _order;

    /// <summary>
    /// Registers a stage. Invalidates the cached execution order.
    /// </summary>
    public void Register(PipelineStage stage)
    {
        if (stage == null)
        {
            throw new ArgumentNullException(nameof(stage));
        }

        _stages.Add(stage);
        _order = null;
    }

    /// <summary>
    /// Runs the pipeline: validates spec, topologically sorts stages, executes in order.
    /// Each stage receives a forked RNG from the main seed so runs are deterministic.
    /// </summary>
    /// <param name="spec">World specification.</param>
    /// <param name="rng">Seeded RNG (e.g. new SeededRng(spec.Seed)).</param>
    /// <returns>Filled WorldState.</returns>
    public WorldState Run(WorldSpec spec, SeededRng rng)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        if (rng == null)
        {
            throw new ArgumentNullException(nameof(rng));
        }

        spec.Validate();

        if (_order == null)
        {
            _order = TopoSort();
        }

        WorldState state = new WorldState();

        foreach (string name in _order)
        {
            PipelineStage? stage = _stages.FirstOrDefault(s => s.Name == name);
            if (stage == null)
            {
                throw new InvalidOperationException($"Stage '{name}' not found.");
            }

            SeededRng stageRng = rng.Fork(stage.Name);
            stage.Action(spec, state, stageRng);
        }

        return state;
    }

    private IReadOnlyList<string> TopoSort()
    {
        Dictionary<string, PipelineStage> byName = _stages.ToDictionary(s => s.Name);
        Dictionary<string, string> productToStage = new Dictionary<string, string>();

        foreach (PipelineStage st in _stages)
        {
            foreach (string p in st.Provides)
            {
                productToStage[p] = st.Name;
            }
        }

        Dictionary<string, List<string>> fwd = new Dictionary<string, List<string>>();
        Dictionary<string, int> inDeg = new Dictionary<string, int>();

        foreach (string n in byName.Keys)
        {
            fwd[n] = new List<string>();
            inDeg[n] = 0;
        }

        foreach (PipelineStage st in _stages)
        {
            foreach (string dep in st.DependsOn)
            {
                if (!productToStage.TryGetValue(dep, out string? src))
                {
                    throw new InvalidOperationException(
                        $"Stage '{st.Name}' depends on '{dep}' which no stage provides.");
                }

                if (src != st.Name)
                {
                    fwd[src].Add(st.Name);
                    inDeg[st.Name] += 1;
                }
            }
        }

        List<string> order = new List<string>();
        Queue<string> queue = new Queue<string>(
            inDeg.Where(kv => kv.Value == 0).Select(kv => kv.Key).OrderBy(x => x));

        while (queue.Count > 0)
        {
            string node = queue.Dequeue();
            order.Add(node);
            foreach (string nb in fwd[node].OrderBy(x => x))
            {
                inDeg[nb] -= 1;
                if (inDeg[nb] == 0)
                {
                    queue.Enqueue(nb);
                }
            }
        }

        if (order.Count != _stages.Count)
        {
            HashSet<string> stuck = new HashSet<string>(byName.Keys);
            foreach (string n in order)
            {
                stuck.Remove(n);
            }

            throw new InvalidOperationException($"Cycle detected involving: {string.Join(", ", stuck)}");
        }

        return order;
    }
}
