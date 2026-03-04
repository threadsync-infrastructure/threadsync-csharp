using System.Text.Json.Serialization;

namespace ThreadSync.Sdk;

public record Connection(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("provider")] string Provider,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("status")] string Status
);
