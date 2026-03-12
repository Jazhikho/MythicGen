using System.Collections.Generic;

namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Holds story hooks derived from a cosmology dossier.
/// </summary>
public sealed class StoryHookSet
{
    /// <summary>
    /// Gets the central story hooks.
    /// </summary>
    public List<string> Hooks { get; } = new List<string>();

    /// <summary>
    /// Gets the writer-facing prompt questions.
    /// </summary>
    public List<string> PromptQuestions { get; } = new List<string>();
}

