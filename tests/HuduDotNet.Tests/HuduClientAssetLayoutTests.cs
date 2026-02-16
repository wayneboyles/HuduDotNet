using System.Net;
using System.Text.Json;

using HuduDotNet.Models.AssetLayouts;
using HuduDotNet.Tests.Helpers;

namespace HuduDotNet.Tests;

public class HuduClientAssetLayoutTests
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

    #region GetAssetLayoutsAsync

    [Fact]
    public async Task GetAssetLayoutsAsync_BuildsQueryString_WithAllFilters()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset_layouts = Array.Empty<object>() }));
        });

        await client.GetAssetLayoutsAsync(name: "Servers", slug: "servers", active: true, updatedAt: "2024-01-01T00:00:00Z,", page: 3);

        Assert.NotNull(captured);
        var query = captured!.RequestUri!.Query;
        Assert.Contains("name=Servers", query);
        Assert.Contains("slug=servers", query);
        Assert.Contains("active=true", query);
        Assert.Contains("updated_at=", query);
        Assert.Contains("page=3", query);
    }

    [Fact]
    public async Task GetAssetLayoutsAsync_NoFilters_OmitsOptionalParams()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset_layouts = Array.Empty<object>() }));
        });

        await client.GetAssetLayoutsAsync();

        var query = captured!.RequestUri!.Query;
        Assert.DoesNotContain("name=", query);
        Assert.DoesNotContain("slug=", query);
        Assert.DoesNotContain("active=", query);
        Assert.DoesNotContain("updated_at=", query);
        Assert.Contains("page=1", query);
    }

    [Fact]
    public async Task GetAssetLayoutsAsync_DeserializesSuccessfully()
    {
        var responseBody = new
        {
            asset_layouts = new[]
            {
                new { id = 1, name = "Servers", slug = "servers", active = true },
                new { id = 2, name = "Workstations", slug = "workstations", active = true }
            }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.GetAssetLayoutsAsync();

        Assert.Equal(2, result.AssetLayouts.Count);
        Assert.Equal("Servers", result.AssetLayouts[0].Name);
        Assert.Equal("Workstations", result.AssetLayouts[1].Name);
    }

    [Fact]
    public async Task GetAssetLayoutsAsync_RequestsCorrectUrl()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset_layouts = Array.Empty<object>() }));
        });

        await client.GetAssetLayoutsAsync();

        Assert.Equal("/api/v1/asset_layouts", captured!.RequestUri!.AbsolutePath);
        Assert.Equal(HttpMethod.Get, captured.Method);
    }

    [Fact]
    public async Task GetAssetLayoutsAsync_401_ThrowsHuduAuthenticationException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("Unauthorized")
            }));

        await Assert.ThrowsAsync<HuduAuthenticationException>(() => client.GetAssetLayoutsAsync());
    }

    #endregion

    #region GetAllAssetLayoutsAsync

    [Fact]
    public async Task GetAllAssetLayoutsAsync_SinglePage_ReturnsAllLayouts()
    {
        var responseBody = new
        {
            asset_layouts = new[]
            {
                new { id = 1, name = "Servers", active = true },
                new { id = 2, name = "Workstations", active = true }
            }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.GetAllAssetLayoutsAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAssetLayoutsAsync_MultiplePages_PaginatesCorrectly()
    {
        var callCount = 0;

        var client = HuduClientFactory.Create((req, _) =>
        {
            callCount++;
            var query = req.RequestUri!.Query;

            if (query.Contains("page=1"))
            {
                // Return exactly 25 items to trigger next page
                var layouts = Enumerable.Range(1, 25)
                    .Select(i => new { id = i, name = $"Layout-{i}", active = true })
                    .ToArray();
                return Task.FromResult(JsonResponse(new { asset_layouts = layouts }));
            }

            // Page 2: return fewer than 25 to stop pagination
            var page2Layouts = Enumerable.Range(26, 3)
                .Select(i => new { id = i, name = $"Layout-{i}", active = true })
                .ToArray();
            return Task.FromResult(JsonResponse(new { asset_layouts = page2Layouts }));
        });

        var result = await client.GetAllAssetLayoutsAsync();

        Assert.Equal(28, result.Count);
        Assert.True(callCount >= 2);
    }

    [Fact]
    public async Task GetAllAssetLayoutsAsync_EmptyResponse_ReturnsEmptyList()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(new { asset_layouts = Array.Empty<object>() })));

        var result = await client.GetAllAssetLayoutsAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAssetLayoutsAsync_PassesFiltersThrough()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset_layouts = Array.Empty<object>() }));
        });

        await client.GetAllAssetLayoutsAsync(name: "Servers", active: true);

        var query = captured!.RequestUri!.Query;
        Assert.Contains("name=Servers", query);
        Assert.Contains("active=true", query);
    }

    #endregion

    #region GetAssetLayoutAsync

    [Fact]
    public async Task GetAssetLayoutAsync_Success_ReturnsLayout()
    {
        var responseBody = new
        {
            asset_layout = new
            {
                id = 5,
                name = "Servers",
                slug = "servers",
                active = true,
                include_passwords = true,
                include_photos = false,
                include_comments = true,
                include_files = true,
                fields = new[]
                {
                    new { id = 1, label = "Hostname", field_type = "Text", position = 1, required = true }
                }
            }
        };

        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(responseBody)));

        var result = await client.GetAssetLayoutAsync(5);

        Assert.Equal(5, result.AssetLayout.Id);
        Assert.Equal("Servers", result.AssetLayout.Name);
        Assert.Equal("servers", result.AssetLayout.Slug);
        Assert.True(result.AssetLayout.Active);
        Assert.True(result.AssetLayout.IncludePasswords);
        Assert.False(result.AssetLayout.IncludePhotos);
        Assert.Single(result.AssetLayout.Fields);
        Assert.Equal("Hostname", result.AssetLayout.Fields[0].Label);
        Assert.Equal("Text", result.AssetLayout.Fields[0].FieldType);
    }

    [Fact]
    public async Task GetAssetLayoutAsync_404_ThrowsHuduNotFoundException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent("Not found")
            }));

        await Assert.ThrowsAsync<HuduNotFoundException>(() => client.GetAssetLayoutAsync(999));
    }

    [Fact]
    public async Task GetAssetLayoutAsync_RequestsCorrectUrl()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset_layout = new { id = 5, name = "Test" } }));
        });

        await client.GetAssetLayoutAsync(5);

        Assert.Equal("/api/v1/asset_layouts/5", captured!.RequestUri!.AbsolutePath);
        Assert.Equal(HttpMethod.Get, captured.Method);
    }

    #endregion

    #region CreateAssetLayoutAsync

    [Fact]
    public async Task CreateAssetLayoutAsync_PostsToCorrectUrl()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset_layout = new { id = 1, name = "New Layout" } }));
        });

        var request = new AssetLayoutCreateRequest
        {
            AssetLayout = new AssetLayoutCreate
            {
                Name = "New Layout",
                Icon = "fas fa-server",
                Color = "#0000FF",
                IconColor = "#FFFFFF"
            }
        };

        await client.CreateAssetLayoutAsync(request);

        Assert.Equal(HttpMethod.Post, captured!.Method);
        Assert.Equal("/api/v1/asset_layouts", captured.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task CreateAssetLayoutAsync_SerializesRequestBody()
    {
        string? requestBody = null;

        var client = HuduClientFactory.Create(async (req, _) =>
        {
            requestBody = await req.Content!.ReadAsStringAsync();
            return JsonResponse(new { asset_layout = new { id = 1, name = "New Layout" } });
        });

        var request = new AssetLayoutCreateRequest
        {
            AssetLayout = new AssetLayoutCreate
            {
                Name = "New Layout",
                Icon = "fas fa-server",
                Color = "#0000FF",
                IconColor = "#FFFFFF",
                IncludePasswords = true,
                IncludeFiles = false,
                Fields = new List<AssetLayoutFieldCreate>
                {
                    new() { Label = "Hostname", FieldType = "Text", Position = 1, Required = true }
                }
            }
        };

        await client.CreateAssetLayoutAsync(request);

        Assert.NotNull(requestBody);
        Assert.Contains("\"asset_layout\"", requestBody!);
        Assert.Contains("\"name\"", requestBody);
        Assert.Contains("New Layout", requestBody);
        Assert.Contains("\"icon\"", requestBody);
        Assert.Contains("fas fa-server", requestBody);
        Assert.Contains("\"include_passwords\"", requestBody);
        Assert.Contains("\"fields\"", requestBody);
        Assert.Contains("Hostname", requestBody);
    }

    [Fact]
    public async Task CreateAssetLayoutAsync_Success_ReturnsLayoutResponse()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(new
            {
                asset_layout = new
                {
                    id = 10,
                    name = "Created Layout",
                    slug = "created-layout",
                    active = true,
                    icon = "fas fa-server"
                }
            })));

        var request = new AssetLayoutCreateRequest
        {
            AssetLayout = new AssetLayoutCreate { Name = "Created Layout", Icon = "fas fa-server" }
        };

        var result = await client.CreateAssetLayoutAsync(request);

        Assert.Equal(10, result.AssetLayout.Id);
        Assert.Equal("Created Layout", result.AssetLayout.Name);
        Assert.Equal("fas fa-server", result.AssetLayout.Icon);
    }

    [Fact]
    public async Task CreateAssetLayoutAsync_400_ThrowsHuduValidationException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("Validation failed")
            }));

        var request = new AssetLayoutCreateRequest
        {
            AssetLayout = new AssetLayoutCreate { Name = "" }
        };

        await Assert.ThrowsAsync<HuduValidationException>(() => client.CreateAssetLayoutAsync(request));
    }

    #endregion

    #region UpdateAssetLayoutAsync

    [Fact]
    public async Task UpdateAssetLayoutAsync_PutsToCorrectUrl()
    {
        HttpRequestMessage? captured = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            captured = req;
            return Task.FromResult(JsonResponse(new { asset_layout = new { id = 5, name = "Updated" } }));
        });

        var request = new AssetLayoutUpdateRequest
        {
            AssetLayout = new AssetLayoutUpdate { Name = "Updated" }
        };

        await client.UpdateAssetLayoutAsync(5, request);

        Assert.Equal(HttpMethod.Put, captured!.Method);
        Assert.Equal("/api/v1/asset_layouts/5", captured.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task UpdateAssetLayoutAsync_SerializesRequestBody()
    {
        string? requestBody = null;

        var client = HuduClientFactory.Create(async (req, _) =>
        {
            requestBody = await req.Content!.ReadAsStringAsync();
            return JsonResponse(new { asset_layout = new { id = 5, name = "Updated Layout" } });
        });

        var request = new AssetLayoutUpdateRequest
        {
            AssetLayout = new AssetLayoutUpdate
            {
                Name = "Updated Layout",
                Active = false,
                Fields = new List<AssetLayoutFieldUpdate>
                {
                    new() { Id = 1, Label = "Updated Field", Position = 1 }
                }
            }
        };

        await client.UpdateAssetLayoutAsync(5, request);

        Assert.NotNull(requestBody);
        Assert.Contains("\"asset_layout\"", requestBody!);
        Assert.Contains("Updated Layout", requestBody);
        Assert.Contains("\"active\"", requestBody);
        Assert.Contains("\"fields\"", requestBody);
        Assert.Contains("Updated Field", requestBody);
    }

    [Fact]
    public async Task UpdateAssetLayoutAsync_Success_ReturnsUpdatedLayout()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(JsonResponse(new
            {
                asset_layout = new
                {
                    id = 5,
                    name = "Updated Layout",
                    active = false,
                    include_passwords = true
                }
            })));

        var request = new AssetLayoutUpdateRequest
        {
            AssetLayout = new AssetLayoutUpdate { Name = "Updated Layout", Active = false }
        };

        var result = await client.UpdateAssetLayoutAsync(5, request);

        Assert.Equal("Updated Layout", result.AssetLayout.Name);
        Assert.False(result.AssetLayout.Active);
        Assert.True(result.AssetLayout.IncludePasswords);
    }

    [Fact]
    public async Task UpdateAssetLayoutAsync_404_ThrowsHuduNotFoundException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent("Not found")
            }));

        var request = new AssetLayoutUpdateRequest
        {
            AssetLayout = new AssetLayoutUpdate { Name = "Nonexistent" }
        };

        await Assert.ThrowsAsync<HuduNotFoundException>(() => client.UpdateAssetLayoutAsync(999, request));
    }

    #endregion

    #region Error Handling

    [Fact]
    public async Task GetAssetLayoutsAsync_429_ThrowsHuduRateLimitException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Content = new StringContent("Rate limited")
            }));

        await Assert.ThrowsAsync<HuduRateLimitException>(() => client.GetAssetLayoutsAsync());
    }

    [Fact]
    public async Task GetAssetLayoutsAsync_403_ThrowsHuduAuthenticationException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden)
            {
                Content = new StringContent("Forbidden")
            }));

        await Assert.ThrowsAsync<HuduAuthenticationException>(() => client.GetAssetLayoutsAsync());
    }

    [Fact]
    public async Task GetAssetLayoutsAsync_500_ThrowsHuduException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("Server error")
            }));

        await Assert.ThrowsAsync<HuduException>(() => client.GetAssetLayoutsAsync());
    }

    #endregion
}
