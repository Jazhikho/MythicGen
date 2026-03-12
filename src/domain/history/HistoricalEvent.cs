namespace MythicWorldGen.Domain.History;

/// <summary>
/// Describes a single event in a historical timeline.
/// </summary>
public sealed class HistoricalEvent
{
    /// <summary>
    /// Gets or sets the timeline label.
    /// </summary>
    public string YearLabel { get; set; } = "Year 0";

    /// <summary>
    /// Gets or sets the event title.
    /// </summary>
    public string Title { get; set; } = "Bootstrap event";

    /// <summary>
    /// Gets or sets the event description.
    /// </summary>
    public string Description { get; set; } = "A placeholder event establishes the existence of the timeline.";
}

