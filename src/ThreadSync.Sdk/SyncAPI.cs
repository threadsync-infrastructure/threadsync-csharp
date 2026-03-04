namespace ThreadSync.Sdk;

public class SyncAPI
{
    private readonly ThreadSyncClient _client;
    internal SyncAPI(ThreadSyncClient client) => _client = client;

    public Task<Sync> CreateAsync(SyncConfig config)
        => _client.RequestAsync<Sync>(HttpMethod.Post, "/syncs", config);

    public Task<Sync> GetAsync(string id)
        => _client.RequestAsync<Sync>(HttpMethod.Get, $"/syncs/{id}");
}
