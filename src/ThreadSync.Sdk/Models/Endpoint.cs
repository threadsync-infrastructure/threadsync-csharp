using System.Text.Json.Serialization;

namespace ThreadSync.Sdk;

public record Endpoint(
    [property: JsonPropertyName("connection")] string Connection,
    [property: JsonPropertyName("object")] string Object,
    [property: JsonPropertyName("table")] string Table
);
