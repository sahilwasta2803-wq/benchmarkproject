using BenchmarkComparison.Mapping;
using BenchmarkComparison.Repositories;
using BenchmarkComparison.Services;
using Xunit;

namespace BenchmarkComparison.Tests;

public sealed class FrameworkTests
{
    [Fact]
    public void Discover_ShouldReturnPublicMethodsForTargetType()
    {
        var mapper = new BenchmarkMapper();
        var discoveryService = new MethodDiscoveryService(mapper);

        var result = discoveryService.Discover(typeof(SampleBenchmarkTargetService).FullName!);

        Assert.NotNull(result);
        Assert.True(result.DiscoveredMethodCount >= 2);
        Assert.Contains(result.Methods, method => method.Name == "GetValue");
        Assert.Contains(result.Methods, method => method.Name == "FormatValue");
    }

    [Fact]
    public void GeneratePlan_ShouldCreateGenericBenchmarkPlan()
    {
        var mapper = new BenchmarkMapper();
        var discoveryService = new MethodDiscoveryService(mapper);
        var templateRepository = new BenchmarkTemplateRepository();
        var generationService = new BenchmarkGenerationService(discoveryService, templateRepository);

        var result = generationService.GeneratePlan(typeof(SampleBenchmarkTargetService).FullName!);

        Assert.Equal("default", result.TemplateId);
        Assert.NotEmpty(result.Methods);
    }
}
