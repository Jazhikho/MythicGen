using System;
using System.Text.Json;

namespace MythicWorldGen.Services.Persistence;

/// <summary>
/// Serializes and deserializes provenance manifests using a JSON-friendly envelope.
/// </summary>
public sealed class ProvenanceManifestService
{
    private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
    };

    /// <summary>
    /// Serializes a provenance manifest to JSON.
    /// </summary>
    /// <param name="manifest">Manifest to serialize.</param>
    /// <returns>Indented JSON text.</returns>
    public string Serialize(ProvenanceManifest manifest)
    {
        if (manifest == null)
        {
            throw new ArgumentNullException(nameof(manifest));
        }

        return JsonSerializer.Serialize(manifest, SerializerOptions);
    }

    /// <summary>
    /// Deserializes a provenance manifest from JSON.
    /// </summary>
    /// <param name="json">JSON text to deserialize.</param>
    /// <returns>A deserialized provenance manifest.</returns>
    public ProvenanceManifest Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("JSON is required.", nameof(json));
        }

        ProvenanceManifest? manifest = JsonSerializer.Deserialize<ProvenanceManifest>(json, SerializerOptions);
        if (manifest == null)
        {
            throw new InvalidOperationException("Failed to deserialize provenance manifest.");
        }

        return manifest;
    }
}
