using System.Net;
using System.Text.Json;

using HuduDotNet.Models.Assets;
using HuduDotNet.Tests.Helpers;

namespace HuduDotNet.Tests;

public class HuduClientAssetTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private static HttpResponseMessage JsonResponse(object body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status)
        {
            Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), System.Text.Encoding.UTF8, "application/json")
        };

    #region GetAssetsAsync

    [Fact]
    public async Task GetAssetsAsync_BuildsQueryString_WithAllFilters()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { assets = Array.Empty<object>() }));
        });

        await client.GetAssetsAsync(companyId: 10, assetLayoutId: 5, name: "Server", archived: true, page: 2, pageSize: 50);

        Assert.NotNull(captured);
        var query = captured!.RequestUri!.Query;
        Assert.Contains("company_id=10", query);
        Assert.Contains("asset_layout_id=5", query);
        Assert.Contains("name=Server", query);
        Assert.Contains("archived=true", query);
        Assert.Contains("page=2", query);
        Assert.Contains("page_size=50", query);
    }

    [Fact]
    public async Task GetAssetsAsync_PageSizeCappedAt1000()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { assets = Array.Empty<object>() }));
        });

        await client.GetAssetsAsync(pageSize: 5000);

        Assert.Contains("page_size=1000", captured!.RequestUri!.Query);
    }

    [Fact]
    public async Task GetAssetsAsync_DeserializesSuccessfully()
    {
        var responseBody = new
        {
            assets = new[]
            {
                new { id = 1, name = "Server-01", company_id = 10, asset_layout_id = 3 },
                new { id = 2, name = "Server-02", company_id = 10, asset_layout_id = 3 }
            }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.GetAssetsAsync();

        Assert.Equal(2, result.Assets.Count);
        Assert.Equal("Server-01", result.Assets[0].Name);
        Assert.Equal("Server-02", result.Assets[1].Name);
    }

    [Fact]
    public async Task GetAssetsAsync_NoFilters_OmitsOptionalParams()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { assets = Array.Empty<object>() }));
        });

        await client.GetAssetsAsync();

        var query = captured!.RequestUri!.Query;
        Assert.DoesNotContain("company_id", query);
        Assert.DoesNotContain("asset_layout_id", query);
        Assert.DoesNotContain("name=", query);
        Assert.DoesNotContain("archived", query);
        Assert.Contains("page=1", query);
        Assert.Contains("page_size=25", query);
    }

    #endregion

    #region GetAssetsByCompanyAsync

    [Fact]
    public async Task GetAssetsByCompanyAsync_SinglePage_ReturnsAllAssets()
    {
        var responseBody = new
        {
            assets = new[]
            {
                new { id = 1, name = "Asset-1", company_id = 10 },
                new { id = 2, name = "Asset-2", company_id = 10 }
            }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.GetAssetsByCompanyAsync(10);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAssetsByCompanyAsync_MultiplePages_PaginatesCorrectly()
    {
        var callCount = 0;

        var client = HuduClientFactory.Create((req, _) =>
        {
            callCount++;
            var query = req.RequestUri!.Query;

            if (query.Contains("page=1"))
            {
                // Return exactly 1000 items to trigger next page
                var assets = Enumerable.Range(1, 1000)
                    .Select(i => new { id = i, name = $"Asset-{i}", company_id = 10 })
                    .ToArray();
                return Task.FromResult(JsonResponse(new { assets }));
            }

            // Page 2: return fewer than 1000 to stop pagination
            var page2Assets = Enumerable.Range(1001, 5)
                .Select(i => new { id = i, name = $"Asset-{i}", company_id = 10 })
                .ToArray();
            return Task.FromResult(JsonResponse(new { assets = page2Assets }));
        });

        var result = await client.GetAssetsByCompanyAsync(10);

        Assert.Equal(1005, result.Count);
        Assert.True(callCount >= 2);
    }

    [Fact]
    public async Task GetAssetsByCompanyAsync_EmptyResponse_ReturnsEmptyList()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(new { assets = Array.Empty<object>() })));

        var result = await client.GetAssetsByCompanyAsync(10);

        Assert.Empty(result);
    }

    #endregion

    #region GetAssetAsync

    [Fact]
    public async Task GetAssetAsync_Success_ReturnsAsset()
    {
        var responseBody = new
        {
            asset = new { id = 42, name = "Test Asset", company_id = 10, asset_layout_id = 3 }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.GetAssetAsync(42);

        Assert.Equal(42, result.Asset.Id);
        Assert.Equal("Test Asset", result.Asset.Name);
    }

    [Fact]
    public async Task GetAssetAsync_404_ThrowsHuduNotFoundException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent("Not found")
            }));

        await Assert.ThrowsAsync<HuduNotFoundException>(() => client.GetAssetAsync(999));
    }

    [Fact]
    public async Task GetAssetAsync_RequestsCorrectUrl()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset = new { id = 42, name = "Test" } }));
        });

        await client.GetAssetAsync(42);

        Assert.Equal("/api/v1/assets/42", captured!.RequestUri!.AbsolutePath);
        Assert.Equal(HttpMethod.Get, captured.Method);
    }

    #endregion

    #region FindAssetByNameAsync

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task FindAssetByNameAsync_EmptyName_ThrowsArgumentException(string? name)
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(new { assets = Array.Empty<object>() })));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.FindAssetByNameAsync(1, name!));
    }

    [Fact]
    public async Task FindAssetByNameAsync_ExactCaseInsensitiveMatch_ReturnsAsset()
    {
        var responseBody = new
        {
            assets = new[]
            {
                new { id = 1, name = "My Server", company_id = 10 },
                new { id = 2, name = "My Server Backup", company_id = 10 }
            }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.FindAssetByNameAsync(10, "my server");

        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
        Assert.Equal("My Server", result.Name);
    }

    [Fact]
    public async Task FindAssetByNameAsync_NoMatch_ReturnsNull()
    {
        var responseBody = new
        {
            assets = new[]
            {
                new { id = 1, name = "Other Asset", company_id = 10 }
            }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.FindAssetByNameAsync(10, "Nonexistent");

        Assert.Null(result);
    }

    #endregion

    #region CreateAssetAsync

    [Fact]
    public async Task CreateAssetAsync_PostsToCorrectUrl()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset = new { id = 1, name = "New Asset" } }));
        });

        var request = new AssetCreateRequest
        {
            Asset = new AssetCreate
            {
                Name = "New Asset",
                CompanyId = 10,
                AssetLayoutId = 3
            }
        };

        await client.CreateAssetAsync(request);

        Assert.Equal(HttpMethod.Post, captured!.Method);
        Assert.Equal("/api/v1/assets", captured.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task CreateAssetAsync_SerializesRequestBody()
    {
        string? requestBody = null;

        var client = HuduClientFactory.Create(async (req, _) =>
        {
            requestBody = await req.Content!.ReadAsStringAsync();
            return JsonResponse(new { asset = new { id = 1, name = "New Asset" } });
        });

        var request = new AssetCreateRequest
        {
            Asset = new AssetCreate
            {
                Name = "New Asset",
                CompanyId = 10,
                AssetLayoutId = 3
            }
        };

        await client.CreateAssetAsync(request);

        Assert.NotNull(requestBody);
        Assert.Contains("\"name\"", requestBody!);
        Assert.Contains("New Asset", requestBody);
        Assert.Contains("\"company_id\"", requestBody);
    }

    [Fact]
    public async Task CreateAssetAsync_Success_ReturnsAssetResponse()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(new
            {
                asset = new { id = 99, name = "Created Asset", company_id = 10, asset_layout_id = 3 }
            })));

        var request = new AssetCreateRequest
        {
            Asset = new AssetCreate { Name = "Created Asset", CompanyId = 10, AssetLayoutId = 3 }
        };

        var result = await client.CreateAssetAsync(request);

        Assert.Equal(99, result.Asset.Id);
        Assert.Equal("Created Asset", result.Asset.Name);
    }

    #endregion

    #region UpdateAssetAsync

    [Fact]
    public async Task UpdateAssetAsync_PutsToCorrectUrl()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset = new { id = 42, name = "Updated" } }));
        });

        var request = new AssetUpdateRequest
        {
            Asset = new AssetUpdate { Name = "Updated" }
        };

        await client.UpdateAssetAsync(42, request);

        Assert.Equal(HttpMethod.Put, captured!.Method);
        Assert.Equal("/api/v1/assets/42", captured.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task UpdateAssetAsync_Success_ReturnsUpdatedAsset()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(new
            {
                asset = new { id = 42, name = "Updated Name", company_id = 10 }
            })));

        var request = new AssetUpdateRequest
        {
            Asset = new AssetUpdate { Name = "Updated Name" }
        };

        var result = await client.UpdateAssetAsync(42, request);

        Assert.Equal("Updated Name", result.Asset.Name);
    }

    #endregion

    #region ArchiveAssetAsync

    [Fact]
    public async Task ArchiveAssetAsync_SendsDeleteRequest()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        });

        await client.ArchiveAssetAsync(42);

        Assert.Equal(HttpMethod.Delete, captured!.Method);
        Assert.Equal("/api/v1/assets/42", captured.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task ArchiveAssetAsync_Success_ReturnsTrue()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));

        var result = await client.ArchiveAssetAsync(42);

        Assert.True(result);
    }

    [Fact]
    public async Task ArchiveAssetAsync_Error_ThrowsException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("Server error")
            }));

        await Assert.ThrowsAsync<HuduException>(() => client.ArchiveAssetAsync(42));
    }

    #endregion

    #region UpsertAssetAsync

    [Fact]
    public async Task UpsertAssetAsync_AssetNotFound_CreatesNew()
    {
        var requestMethods = new List<(HttpMethod Method, string Path)>();

        var client = HuduClientFactory.Create((req, _) =>
        {
            requestMethods.Add((req.Method, req.RequestUri!.AbsolutePath));

            // First call: GetAssetsAsync (search) - return empty
            if (req.Method == HttpMethod.Get && req.RequestUri.AbsolutePath == "/api/v1/assets")
            {
                return Task.FromResult(JsonResponse(new { assets = Array.Empty<object>() }));
            }

            // Second call: CreateAssetAsync - return created asset
            if (req.Method == HttpMethod.Post)
            {
                return Task.FromResult(JsonResponse(new
                {
                    asset = new { id = 100, name = "New Asset", company_id = 10, asset_layout_id = 3 }
                }));
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        });

        var fields = new List<AssetFieldValue>
        {
            new() { Label = "Field1", Value = "Value1" }
        };

        var result = await client.UpsertAssetAsync(10, 3, "New Asset", fields);

        Assert.Equal(100, result.Asset.Id);
        Assert.Contains(requestMethods, r => r.Method == HttpMethod.Post);
    }

    [Fact]
    public async Task UpsertAssetAsync_AssetExists_UpdatesExisting()
    {
        var requestMethods = new List<(HttpMethod Method, string Path)>();

        var client = HuduClientFactory.Create((req, _) =>
        {
            requestMethods.Add((req.Method, req.RequestUri!.AbsolutePath));

            // Search returns existing asset
            if (req.Method == HttpMethod.Get && req.RequestUri.AbsolutePath == "/api/v1/assets")
            {
                return Task.FromResult(JsonResponse(new
                {
                    assets = new[]
                    {
                        new { id = 50, name = "Existing Asset", company_id = 10, asset_layout_id = 3 }
                    }
                }));
            }

            // Update call
            if (req.Method == HttpMethod.Put)
            {
                return Task.FromResult(JsonResponse(new
                {
                    asset = new { id = 50, name = "Existing Asset", company_id = 10, asset_layout_id = 3 }
                }));
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        });

        var fields = new List<AssetFieldValue>
        {
            new() { Label = "Field1", Value = "Updated" }
        };

        var result = await client.UpsertAssetAsync(10, 3, "Existing Asset", fields);

        Assert.Equal(50, result.Asset.Id);
        Assert.Contains(requestMethods, r => r.Method == HttpMethod.Put && r.Path == "/api/v1/assets/50");
        Assert.DoesNotContain(requestMethods, r => r.Method == HttpMethod.Post);
    }

    #endregion
}
