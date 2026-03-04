namespace ThreadSync.Sdk;

public class ConnectionsAPI
{
    private readonly ThreadSyncClient _client;
    internal ConnectionsAPI(ThreadSyncClient client) => _client = client;

    public Task<Connection> CreateAsync(string provider)
        => _client.RequestAsync<Connection>(HttpMethod.Post, "/connections", new { provider });

    public Task<Connection> GetAsync(string id)
        => _client.RequestAsync<Connection>(HttpMethod.Get, $"/connections/{id}");
}
