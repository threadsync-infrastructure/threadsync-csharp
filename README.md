# ThreadSync C# SDK

![NuGet](https://img.shields.io/nuget/v/ThreadSync.Sdk)
![License](https://img.shields.io/badge/license-MIT-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)

Official C# SDK for the [ThreadSync](https://threadsync.io) API — enterprise data integration platform.

## Installation

> **Preview**: SDKs are in preview and installed from GitHub. NuGet packages will be available at GA.

```bash
git clone https://github.com/threadsync-infrastructure/threadsync-csharp.git
```

Then add a project reference to your `.csproj`:

```xml
<ProjectReference Include="../threadsync-csharp/src/ThreadSync.Sdk/ThreadSync.Sdk.csproj" />
```

## Quick Start

```csharp
using ThreadSync.Sdk;

var client = new ThreadSyncClient("your-bearer-token");

// Create a connection
var connection = await client.Connections.CreateAsync("salesforce");
Console.WriteLine($"Connection ID: {connection.Id}, Status: {connection.Status}");

// Retrieve a connection
var fetched = await client.Connections.GetAsync(connection.Id);

// Create a sync
var config = new SyncConfig(
    Source: new Endpoint(
        Connection: "conn_salesforce_123",
        Object: "Contact",
        Table: "contacts"
    ),
    Destination: new Endpoint(
        Connection: "conn_postgres_456",
        Object: "record",
        Table: "salesforce_contacts"
    ),
    Schedule: "0 * * * *"
);

var sync = await client.Sync.CreateAsync(config);
Console.WriteLine($"Sync ID: {sync.Id}, Status: {sync.Status}");

// Check sync status
var status = await client.Sync.GetAsync(sync.Id);
Console.WriteLine($"Records synced: {status.RecordsSynced}");
```

## API Reference

### `ThreadSyncClient`

| Parameter | Type | Description |
|-----------|------|-------------|
| `bearerToken` | `string` | Your ThreadSync API key |
| `baseUrl` | `string?` | Override the API base URL (optional) |

### `client.Connections`

| Method | Description |
|--------|-------------|
| `CreateAsync(provider)` | Create a new connection |
| `GetAsync(id)` | Retrieve a connection by ID |

### `client.Sync`

| Method | Description |
|--------|-------------|
| `CreateAsync(config)` | Create a new sync job |
| `GetAsync(id)` | Retrieve a sync job by ID |

## Models

- **`Connection`** — `Id`, `Provider`, `Name`, `Status`
- **`SyncConfig`** — `Source` (Endpoint), `Destination` (Endpoint), `Schedule`
- **`Endpoint`** — `Connection`, `Object`, `Table`
- **`Sync`** — `Id`, `Status`, `RecordsSynced`

## Requirements

- .NET 8.0 or later

## License

MIT — see [LICENSE](LICENSE) for details.
