using BenchmarkComparison.Options;
using BenchmarkComparison.Mapping;
using BenchmarkComparison.Repositories;
using BenchmarkComparison.Services;
using BenchmarkComparison.Validators;

namespace BenchmarkComparison.Extensions
{
    /// <summary>
    /// Registers the reusable benchmark agent framework services with the dependency injection container.
    /// </summary>
    public static class BenchmarkAgentServiceCollectionExtensions
    {
        public static IServiceCollection AddBenchmarkAgent(this IServiceCollection services, Action<BenchmarkAgentOptions>? configure = null)
        {
            ArgumentNullException.ThrowIfNull(services);

            var configuredOptions = new BenchmarkAgentOptions();
            configure?.Invoke(configuredOptions);

            services.AddOptions<BenchmarkAgentOptions>()
                .Configure(opt =>
                {
                    opt.Enabled = configuredOptions.Enabled;
                    opt.PackageId = configuredOptions.PackageId;
                    opt.Version = configuredOptions.Version;
                    opt.PackageSource = configuredOptions.PackageSource;
                    opt.FeedUrl = configuredOptions.FeedUrl;
                    opt.Username = configuredOptions.Username;
                    opt.Token = configuredOptions.Token;
                    opt.AllowPrerelease = configuredOptions.AllowPrerelease;
                    opt.AdditionalSources = configuredOptions.AdditionalSources;
                });

            if (!configuredOptions.Enabled)
            {
                return services;
            }

            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddSingleton<IBenchmarkMapper, BenchmarkMapper>();
            services.AddSingleton<IBenchmarkRequestValidator, BenchmarkRequestValidator>();
            services.AddSingleton<IBenchmarkTemplateRepository, BenchmarkTemplateRepository>();

            services.AddScoped<IMethodDiscoveryService, MethodDiscoveryService>();
            services.AddScoped<IBenchmarkGenerationService, BenchmarkGenerationService>();
            services.AddScoped<IBenchmarkExecutionService, BenchmarkExecutionService>();
            services.AddScoped<IBenchmarkResultAnalysisService, BenchmarkResultAnalysisService>();

            return services;
        }

        public static IServiceCollection AddBenchmarkAgent(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(configuration);

            services.Configure<BenchmarkAgentOptions>(configuration.GetSection(BenchmarkAgentOptions.SectionName));
            return services.AddBenchmarkAgent(options =>
            {
                var section = configuration.GetSection(BenchmarkAgentOptions.SectionName);
                var configured = section.Get<BenchmarkAgentOptions>() ?? new BenchmarkAgentOptions();
                options.Enabled = configured.Enabled;
                options.PackageId = configured.PackageId;
                options.Version = configured.Version;
                options.PackageSource = configured.PackageSource;
                options.FeedUrl = configured.FeedUrl;
                options.Username = configured.Username;
                options.Token = configured.Token;
                options.AllowPrerelease = configured.AllowPrerelease;
                options.AdditionalSources = configured.AdditionalSources;
            });
        }
    }
}
