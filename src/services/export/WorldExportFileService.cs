using System;
using System.IO;
using Godot;
using MythicWorldGen.Domain.Export;

namespace MythicWorldGen.Services.Export;

/// <summary>
/// Writes exported world dossiers to the user data directory.
/// </summary>
public sealed class WorldExportFileService
{
    /// <summary>
    /// Writes an export document to the default user export directory.
    /// </summary>
    /// <param name="worldName">World name for the file stem.</param>
    /// <param name="archetypeId">Archetype identifier for the file stem.</param>
    /// <param name="seed">Generation seed for the file stem.</param>
    /// <param name="document">Serialized export document.</param>
    /// <returns>The absolute output path.</returns>
    public string WriteToDefaultDirectory(string worldName, string archetypeId, int seed, WorldExportDocument document)
    {
        if (string.IsNullOrWhiteSpace(worldName))
        {
            throw new ArgumentException("WorldName is required.", nameof(worldName));
        }

        if (string.IsNullOrWhiteSpace(archetypeId))
        {
            throw new ArgumentException("ArchetypeId is required.", nameof(archetypeId));
        }

        if (document == null)
        {
            throw new ArgumentNullException(nameof(document));
        }

        string safeWorldName = Sanitize(worldName);
        string safeArchetype = Sanitize(archetypeId);
        string baseDirectory = ProjectSettings.GlobalizePath("user://exports");
        Directory.CreateDirectory(baseDirectory);

        string fileName = $"{safeWorldName}_{safeArchetype}_{seed}.{document.FileExtension}";
        string outputPath = Path.Combine(baseDirectory, fileName);
        File.WriteAllText(outputPath, document.Content);
        return outputPath;
    }

    private static string Sanitize(string value)
    {
        string sanitized = value.Trim().ToLowerInvariant().Replace(" ", "_", StringComparison.Ordinal);
        char[] invalidCharacters = Path.GetInvalidFileNameChars();
        for (int index = 0; index < invalidCharacters.Length; index += 1)
        {
            sanitized = sanitized.Replace(invalidCharacters[index], '_');
        }

        return sanitized;
    }
}
