using HuduDotNet.Configuration;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using Polly;
using Polly.Extensions.Http;

namespace HuduDotNet;

/// <summary>
/// Extension methods for configuring Hudu services.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Adds Hudu client services to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddHuduClient(this IServiceCollection services, IConfiguration configuration)
    {
        return AddHuduClient(services, configuration.GetSection(HuduOptions.SectionName));
    }

    /// <summary>
    /// Adds Hudu client services to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configSection">The configuration section containing Hudu options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddHuduClient(this IServiceCollection services, IConfigurationSection configSection)
    {
        services.Configure<HuduOptions>(configSection);

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<HuduOptions>>().Value;
            options.Validate();
            return options;
        });

        services.AddHttpClient<IHuduClient, HuduClient>()
            .AddPolicyHandler((sp, _) =>
            {
                var options = sp.GetRequiredService<HuduOptions>();

                if (!options.EnableRetry)
                {
                    return Policy.NoOpAsync<HttpResponseMessage>();
                }

                return HttpPolicyExtensions
                    .HandleTransientHttpError()
                    .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    .WaitAndRetryAsync(
                        options.MaxRetryAttempts,
                        retryAttempt => TimeSpan.FromSeconds(options.RetryDelaySeconds * Math.Pow(2, retryAttempt - 1)));
            });

        return services;
    }

    /// <summary>
    /// Adds Hudu client services to the dependency injection container with explicit options.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">Action to configure options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddHuduClient(this IServiceCollection services, Action<HuduOptions> configureOptions)
    {
        var options = new HuduOptions();
        configureOptions(options);
        options.Validate();

        services.AddSingleton(options);

        services.AddHttpClient<IHuduClient, HuduClient>()
            .AddPolicyHandler((sp, _) =>
            {
                var huduOptions = sp.GetRequiredService<HuduOptions>();

                if (!huduOptions.EnableRetry)
                {
                    return Policy.NoOpAsync<HttpResponseMessage>();
                }

                return HttpPolicyExtensions
                    .HandleTransientHttpError()
                    .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    .WaitAndRetryAsync(
                        huduOptions.MaxRetryAttempts,
                        retryAttempt => TimeSpan.FromSeconds(huduOptions.RetryDelaySeconds * Math.Pow(2, retryAttempt - 1)));
            });

        return services;
    }
}