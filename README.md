# HuduDotNet

A .NET client library for the [Hudu](https://www.hudu.com/) IT documentation API. Built on .NET 10 with full async support, dependency injection integration, and automatic retry policies via Polly.

## Project Goals

- Provide a clean, strongly-typed wrapper around the Hudu REST API
- First-class support for dependency injection and the .NET options pattern
- Built-in resilience with configurable retry policies and exponential backoff
- Comprehensive error handling with typed exceptions for common HTTP failures

## Installation

Install via the .NET CLI:

```bash
dotnet add package HuduDotNet --prerelease
```

Or via the NuGet Package Manager:

```powershell
Install-Package HuduDotNet -Pre
```

## Quick Start

Register the client in your DI container:

```csharp
services.AddHuduClient(options =>
{
    options.BaseUrl = "https://your-hudu-instance.com";
    options.ApiKey = "your-api-key";
});
```

Or bind from configuration:

```csharp
services.AddHuduClient(configuration);
```

With an `appsettings.json` section:

```json
{
  "Hudu": {
    "BaseUrl": "https://your-hudu-instance.com",
    "ApiKey": "your-api-key"
  }
}
```

Then inject and use `IHuduClient`:

```csharp
public class MyService(IHuduClient huduClient)
{
    public async Task DoWorkAsync(CancellationToken ct)
    {
        var assets = await huduClient.GetAssetsByCompanyAsync(companyId: 1, cancellationToken: ct);
    }
}
```

Full appsettings.json reference:

```json
{
  "Hudu": {
    "BaseUrl": "https://your-hudu-instance.com",
    "ApiKey": "your-api-key",
    "TimeoutSeconds": 30,
    "EnableRetry": true,
    "MaxRetryAttempts": 3,
    "RetryDelaySeconds": 1
  }
}
```

## Release Notes

### v.0.0.2

- Added AssetLayouts
- Added full appsettings.json settings reference

### v0.0.1-beta

- Initial release
- Assets API: list, get, find, create, update, archive, and upsert
- Dependency injection integration via `AddHuduClient()` with three configuration overloads
- Polly-based retry policies with configurable exponential backoff
- Typed exception hierarchy: `HuduApiException`, `HuduAuthenticationException`, `HuduNotFoundException`, `HuduRateLimitException`, `HuduValidationException`

## License

This project is licensed under the [MIT License](LICENSE).
