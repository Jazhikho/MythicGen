namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// A single validation issue reported by the surface validator.
/// </summary>
public sealed class SurfaceValidationIssue
{
    /// <summary>
    /// Gets the issue code for programmatic handling.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the human-readable message.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the severity.
    /// </summary>
    public SurfaceValidationSeverity Severity { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SurfaceValidationIssue"/> class.
    /// </summary>
    /// <param name="code">Issue code.</param>
    /// <param name="message">Human-readable message.</param>
    /// <param name="severity">Severity level.</param>
    public SurfaceValidationIssue(string code, string message, SurfaceValidationSeverity severity)
    {
        Code = code ?? string.Empty;
        Message = message ?? string.Empty;
        Severity = severity;
    }
}

/// <summary>
/// Severity of a validation issue.
/// </summary>
public enum SurfaceValidationSeverity
{
    /// <summary>
    /// Informational only.
    /// </summary>
    Info,

    /// <summary>
    /// Warning; may still allow rendering.
    /// </summary>
    Warning,

    /// <summary>
    /// Error; validation fails.
    /// </summary>
    Error,
}
