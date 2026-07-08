using BenchmarkComparison.Models;

namespace BenchmarkComparison.Repositories
{
    /// <summary>
    /// Provides reusable benchmark templates for the framework.
    /// </summary>
    public interface IBenchmarkTemplateRepository
    {
        IReadOnlyList<BenchmarkTemplateDefinition> GetTemplates();
    }

    /// <summary>
    /// In-memory repository for benchmark template definitions.
    /// </summary>
    public sealed class BenchmarkTemplateRepository : IBenchmarkTemplateRepository
    {
        public IReadOnlyList<BenchmarkTemplateDefinition> GetTemplates()
        {
            return new List<BenchmarkTemplateDefinition>
            {
                new()
                {
                    Id = "default",
                    Name = "Default",
                    Description = "A generic benchmark plan template for discovered public methods.",
                    Category = "General"
                },
                new()
                {
                    Id = "reflection",
                    Name = "Reflection",
                    Description = "A reflection-based template that inspects and reports discovered methods.",
                    Category = "Discovery"
                },
                new()
                {
                    Id = "benchmarkdotnet",
                    Name = "BenchmarkDotNet",
                    Description = "Generates a BenchmarkDotNet class that benchmarks the selected methods and compares their outcomes.",
                    Category = "Benchmarking"
                }
            };
        }
    }
}
