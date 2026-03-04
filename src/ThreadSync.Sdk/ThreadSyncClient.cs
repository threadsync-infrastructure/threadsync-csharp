using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ThreadSync.Sdk;

public class ThreadSyncClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json;

    public ConnectionsAPI Connections { get; }
    public SyncAPI Sync { get; }

    public ThreadSyncClient(string bearerToken, string? baseUrl = null)
    {
        _http = new HttpClient { BaseAddress = new Uri(baseUrl ?? "https://api.threadsync.io/v1") };
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("ThreadSync.Sdk/0.1.0");
        _json = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        Connections = new ConnectionsAPI(this);
        Sync = new SyncAPI(this);
    }

    internal async Task<T> RequestAsync<T>(HttpMethod method, string path, object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        if (body != null)
            request.Content = new StringContent(JsonSerializer.Serialize(body, _json), Encoding.UTF8, "application/json");

        var response = await _http.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"ThreadSync API error {(int)response.StatusCode}: {content}");

        return JsonSerializer.Deserialize<T>(content, _json)!;
    }
}
