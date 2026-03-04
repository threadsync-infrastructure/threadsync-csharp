using System.Text.Json.Serialization;

namespace ThreadSync.Sdk;

public record SyncConfig(
    [property: JsonPropertyName("source")] Endpoint Source,
    [property: JsonPropertyName("destination")] Endpoint Destination,
    [property: JsonPropertyName("schedule")] string Schedule
);
