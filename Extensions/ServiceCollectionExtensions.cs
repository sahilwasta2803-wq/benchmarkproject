using BenchmarkComparison.Mapping;
using BenchmarkComparison.Repositories;
using BenchmarkComparison.Services;
using BenchmarkComparison.Validators;

namespace BenchmarkComparison.Extensions
{
    /// <summary>
    /// Registers the reusable benchmark framework services with the dependency injection container.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBenchmarkFramework(this IServiceCollection services)
        {
            return services.AddBenchmarkAgent();
        }
    }
}
