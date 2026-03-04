using System.Text.Json.Serialization;

namespace ThreadSync.Sdk;

public record Sync(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("records_synced")] int RecordsSynced
);
