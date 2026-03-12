using System.Collections.Generic;

namespace MythicWorldGen.Domain.History;

/// <summary>
/// Holds an ordered set of historical events for a world profile.
/// </summary>
public sealed class HistoricalTimeline
{
    /// <summary>
    /// Gets the recorded historical events.
    /// </summary>
    public List<HistoricalEvent> Events { get; } = new List<HistoricalEvent>();
}

