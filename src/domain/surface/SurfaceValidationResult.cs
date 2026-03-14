using System.Collections.Generic;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Result of surface package validation.
/// </summary>
public sealed class SurfaceValidationResult
{
    /// <summary>
    /// Gets whether validation passed (no errors).
    /// </summary>
    public bool IsValid { get; }

    /// <summary>
    /// Gets the list of validation issues.
    /// </summary>
    public IReadOnlyList<SurfaceValidationIssue> Issues { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SurfaceValidationResult"/> class.
    /// </summary>
    /// <param name="isValid">Whether validation passed.</param>
    /// <param name="issues">List of issues.</param>
    public SurfaceValidationResult(bool isValid, IReadOnlyList<SurfaceValidationIssue> issues)
    {
        IsValid = isValid;
        Issues = issues ?? new List<SurfaceValidationIssue>();
    }

    /// <summary>
    /// Creates a successful validation result.
    /// </summary>
    /// <param name="warnings">Optional warnings.</param>
    /// <returns>A valid result.</returns>
    public static SurfaceValidationResult Success(IReadOnlyList<SurfaceValidationIssue>? warnings = null)
    {
        return new SurfaceValidationResult(true, warnings ?? new List<SurfaceValidationIssue>());
    }

    /// <summary>
    /// Creates a failed validation result.
    /// </summary>
    /// <param name="issues">Validation errors (and optional warnings).</param>
    /// <returns>An invalid result.</returns>
    public static SurfaceValidationResult Failure(IReadOnlyList<SurfaceValidationIssue> issues)
    {
        return new SurfaceValidationResult(false, issues);
    }
}
