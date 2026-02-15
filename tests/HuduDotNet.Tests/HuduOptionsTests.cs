using HuduDotNet.Configuration;

namespace HuduDotNet.Tests;

public class HuduOptionsTests
{
    private static HuduOptions CreateValidOptions() => new()
    {
        BaseUrl = "https://test.huducloud.com",
        ApiKey = "test-api-key",
        TimeoutSeconds = 30,
        MaxRetryAttempts = 3,
        RetryDelaySeconds = 1
    };

    [Fact]
    public void Validate_ValidOptions_DoesNotThrow()
    {
        var options = CreateValidOptions();

        var exception = Record.Exception(() => options.Validate());

        Assert.Null(exception);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyBaseUrl_ThrowsArgumentException(string? baseUrl)
    {
        var options = CreateValidOptions();
        options.BaseUrl = baseUrl ?? "";

        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Fact]
    public void Validate_InvalidBaseUrl_ThrowsArgumentException()
    {
        var options = CreateValidOptions();
        options.BaseUrl = "not-a-valid-url";

        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_EmptyApiKey_ThrowsArgumentException(string? apiKey)
    {
        var options = CreateValidOptions();
        options.ApiKey = apiKey ?? "";

        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_InvalidTimeoutSeconds_ThrowsArgumentException(int timeout)
    {
        var options = CreateValidOptions();
        options.TimeoutSeconds = timeout;

        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-5)]
    public void Validate_NegativeMaxRetryAttempts_ThrowsArgumentException(int retryAttempts)
    {
        var options = CreateValidOptions();
        options.MaxRetryAttempts = retryAttempts;

        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Validate_NegativeRetryDelaySeconds_ThrowsArgumentException(int retryDelay)
    {
        var options = CreateValidOptions();
        options.RetryDelaySeconds = retryDelay;

        Assert.Throws<ArgumentException>(() => options.Validate());
    }
}
