using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using BenchmarkDotNet.Running;
using BenchmarkComparison.DTOs;
using BenchmarkComparison.Mapping;
using BenchmarkComparison.Models;
using BenchmarkComparison.Repositories;
using BenchmarkComparison.Validators;

namespace BenchmarkComparison.Services
{
    /// <summary>
    /// Discovers public instance methods on a target type via reflection.
    /// </summary>
    public interface IMethodDiscoveryService
    {
        BenchmarkDiscoveryResponseDto Discover(string targetTypeName, string? assemblyName = null, string? methodName = null);
    }

    /// <summary>
    /// Generates generic benchmark plans from discovered methods.
    /// </summary>
    public interface IBenchmarkGenerationService
    {
        BenchmarkPlanDto GeneratePlan(string targetTypeName, string? methodName = null, string templateId = "default", List<string>? selectedMethodNames = null);
    }

    /// <summary>
    /// Executes benchmark methods for a discovered target type.
    /// </summary>
    public interface IBenchmarkExecutionService
    {
        BenchmarkExecutionResultDto Execute(string targetTypeName, string? methodName = null, string templateId = "default", List<string>? selectedMethodNames = null);
    }

    /// <summary>
    /// Analyzes benchmark execution results to produce simple summaries.
    /// </summary>
    public interface IBenchmarkResultAnalysisService
    {
        string Analyze(BenchmarkExecutionResultDto result);
    }

    /// <summary>
    /// Default reflection-based method discovery service.
    /// </summary>
    public sealed class MethodDiscoveryService : IMethodDiscoveryService
    {
        private readonly IBenchmarkMapper _mapper;

        public MethodDiscoveryService(IBenchmarkMapper mapper)
        {
            _mapper = mapper;
        }

        public BenchmarkDiscoveryResponseDto Discover(string targetTypeName, string? assemblyName = null, string? methodName = null)
        {
            var assembly = ResolveAssembly(assemblyName);
            var targetType = assembly.GetType(targetTypeName, throwOnError: false)
                ?? throw new InvalidOperationException($"Unable to resolve type '{targetTypeName}'.");

            var methods = targetType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(method => string.IsNullOrWhiteSpace(methodName) || method.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase))
                .Where(method => !method.IsSpecialName)
                .Select(_mapper.Map)
                .OrderBy(method => method.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new BenchmarkDiscoveryResponseDto
            {
                TargetTypeName = targetType.FullName ?? targetType.Name,
                DiscoveredMethodCount = methods.Count,
                Methods = methods
            };
        }

        private static Assembly ResolveAssembly(string? assemblyName)
        {
            if (!string.IsNullOrWhiteSpace(assemblyName))
            {
                return Assembly.Load(assemblyName);
            }

            var entryAssembly = Assembly.GetEntryAssembly();
            if (entryAssembly is not null)
            {
                return entryAssembly;
            }

            var executingAssembly = Assembly.GetExecutingAssembly();
            var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();
            var candidate = loadedAssemblies.FirstOrDefault(assembly => assembly.GetTypes().Any(type => type.FullName == "BenchmarkComparison.Services.SampleBenchmarkTargetService"));
            return candidate ?? executingAssembly;
        }
    }

    /// <summary>
    /// Generates benchmark plans based on discovered methods.
    /// </summary>
    public sealed class BenchmarkGenerationService : IBenchmarkGenerationService
    {
        private readonly IMethodDiscoveryService _discoveryService;
        private readonly IBenchmarkTemplateRepository _templateRepository;

        public BenchmarkGenerationService(IMethodDiscoveryService discoveryService, IBenchmarkTemplateRepository templateRepository)
        {
            _discoveryService = discoveryService;
            _templateRepository = templateRepository;
        }

        public BenchmarkPlanDto GeneratePlan(string targetTypeName, string? methodName = null, string templateId = "default", List<string>? selectedMethodNames = null)
        {
            var discovery = _discoveryService.Discover(targetTypeName, methodName: methodName);
            var template = _templateRepository.GetTemplates().FirstOrDefault(item => item.Id.Equals(templateId, StringComparison.OrdinalIgnoreCase))
                ?? _templateRepository.GetTemplates().First();

            var selectedMethods = discovery.Methods
                .Where(method => selectedMethodNames is null || selectedMethodNames.Count == 0 || selectedMethodNames.Contains(method.Name, StringComparer.OrdinalIgnoreCase))
                .ToList();

            var generatedSource = BuildGeneratedBenchmarkSourceForTemplate(targetTypeName, selectedMethods, template.Id);

            return new BenchmarkPlanDto
            {
                TemplateId = template.Id,
                TemplateName = template.Name,
                Description = template.Description,
                Methods = selectedMethods.Select(method => new BenchmarkMethodDto
                {
                    Name = method.Name,
                    Signature = method.Signature,
                    ReturnType = method.ReturnType,
                    Parameters = method.Parameters
                }).ToList(),
                GeneratedSource = generatedSource
            };
        }

        private static string BuildGeneratedBenchmarkSourceForTemplate(string targetTypeName, IReadOnlyList<DiscoveredMethodDto> methods, string templateId)
        {
            if (methods.Count == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();
            builder.AppendLine("using BenchmarkDotNet.Attributes;");
            builder.AppendLine("using System.Reflection;");
            builder.AppendLine();
            builder.AppendLine("namespace BenchmarkComparison.Generated;");
            builder.AppendLine();
            builder.AppendLine("[MemoryDiagnoser]");
            builder.AppendLine("[SimpleJob]");
            builder.AppendLine("public class GeneratedBenchmark");
            builder.AppendLine("{");
            builder.AppendLine($"    private readonly Type _targetType = typeof({targetTypeName});");
            builder.AppendLine("    private readonly object? _instance;");
            builder.AppendLine();
            builder.AppendLine("    public GeneratedBenchmark()");
            builder.AppendLine("    {");
            builder.AppendLine("        _instance = CreateTarget();");
            builder.AppendLine("    }");
            builder.AppendLine();
            builder.AppendLine("    private object? CreateTarget()");
            builder.AppendLine("    {");
            builder.AppendLine("        if (_targetType.IsAbstract || _targetType.IsInterface || (_targetType.IsSealed && _targetType.IsAbstract))");
            builder.AppendLine("        {");
            builder.AppendLine("            return null;");
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        return Activator.CreateInstance(_targetType);");
            builder.AppendLine("    }");
            builder.AppendLine();

            foreach (var method in methods)
            {
                builder.AppendLine($"    [Benchmark(Description = \"{method.Name}\")]" );
                builder.AppendLine($"    public void {method.Name}()");
                builder.AppendLine("    {");
                builder.AppendLine($"        var methodInfo = _targetType.GetMethod(\"{method.Name}\", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);");
                builder.AppendLine("        if (methodInfo is null)");
                builder.AppendLine("        {");
                builder.AppendLine("            return;");
                builder.AppendLine("        }");
                builder.AppendLine("        var instance = methodInfo.IsStatic ? null : _instance;");
                builder.AppendLine("        methodInfo.Invoke(instance, Array.Empty<object?>());");
                builder.AppendLine("    }");
                builder.AppendLine();
            }

            builder.AppendLine("}");

            return builder.ToString();
        }
    }

    /// <summary>
    /// Executes benchmark methods generically via reflection.
    /// </summary>
    public sealed class BenchmarkExecutionService : IBenchmarkExecutionService
    {
        private readonly IMethodDiscoveryService _discoveryService;

        public BenchmarkExecutionService(IMethodDiscoveryService discoveryService)
        {
            _discoveryService = discoveryService;
        }

        public BenchmarkExecutionResultDto Execute(string targetTypeName, string? methodName = null, string templateId = "default", List<string>? selectedMethodNames = null)
        {
            var discovery = _discoveryService.Discover(targetTypeName, methodName: methodName);
            var methodsToRun = discovery.Methods
                .Where(method => selectedMethodNames is null || selectedMethodNames.Count == 0 || selectedMethodNames.Contains(method.Name, StringComparer.OrdinalIgnoreCase))
                .ToList();
            var type = Type.GetType(targetTypeName, throwOnError: false)
                ?? AppDomain.CurrentDomain.GetAssemblies()
                    .Select(assembly => assembly.GetType(targetTypeName, throwOnError: false))
                    .FirstOrDefault(candidate => candidate is not null);

            if (type is null)
            {
                throw new InvalidOperationException($"Unable to resolve type '{targetTypeName}'.");
            }

            var instance = CreateTargetInstance(type);
            var results = new List<ExecutionResultItemDto>();
            var comparisonRows = new List<BenchmarkComparisonRowDto>();

            foreach (var method in methodsToRun)
            {
                try
                {
                    var methodInfo = type.GetMethod(method.Name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly);
                    if (methodInfo is null)
                    {
                        results.Add(new ExecutionResultItemDto
                        {
                            Name = method.Name,
                            Status = "Failed",
                            Error = "Method was not found."
                        });
                        continue;
                    }

                    var parameters = methodInfo.GetParameters();
                    var arguments = parameters.Length == 0
                        ? Array.Empty<object?>()
                        : parameters.Select(parameter => CreateDefaultValue(parameter.ParameterType)).ToArray();

                    var samples = MeasureMethod(methodInfo, instance, arguments, 5);
                    var mean = samples.Average(sample => sample.DurationMs);
                    var median = CalculateMedian(samples.Select(sample => sample.DurationMs));
                    var variance = samples.Any() ? samples.Sum(sample => Math.Pow(sample.DurationMs - mean, 2)) / samples.Count : 0;
                    var stdDev = Math.Sqrt(variance);
                    var error = samples.Any() ? stdDev / Math.Sqrt(samples.Count) : 0;
                    var allocatedMemory = samples.Sum(sample => sample.AllocatedBytes) / Math.Max(samples.Count, 1);

                    results.Add(new ExecutionResultItemDto
                    {
                        Name = method.Name,
                        Status = "Succeeded",
                        DurationMs = mean,
                        Result = methodInfo.IsStatic ? methodInfo.Invoke(null, arguments)?.ToString() : methodInfo.Invoke(instance, arguments)?.ToString()
                    });

                    comparisonRows.Add(new BenchmarkComparisonRowDto
                    {
                        MethodName = method.Name,
                        Mean = mean,
                        Median = median,
                        StdDev = stdDev,
                        Error = error,
                        AllocatedMemoryBytes = allocatedMemory,
                        Rank = 0,
                        Ratio = 1
                    });
                }
                catch (Exception ex)
                {
                    results.Add(new ExecutionResultItemDto
                    {
                        Name = method.Name,
                        Status = "Failed",
                        Error = ex.Message
                    });
                }
            }

            _ = RunGeneratedBenchmarkDotNet(type, methodsToRun, templateId);
            if (comparisonRows.Count > 0)
            {
                var fastest = comparisonRows.Min(row => row.Mean);
                comparisonRows = comparisonRows
                    .OrderBy(row => row.Mean)
                    .Select((row, index) => new BenchmarkComparisonRowDto
                    {
                        MethodName = row.MethodName,
                        Mean = row.Mean,
                        Median = row.Median,
                        StdDev = row.StdDev,
                        Error = row.Error,
                        AllocatedMemoryBytes = row.AllocatedMemoryBytes,
                        Rank = index + 1,
                        Ratio = fastest == 0 ? 1 : row.Mean / fastest
                    })
                    .ToList();
            }

            return new BenchmarkExecutionResultDto
            {
                TargetTypeName = type.FullName ?? type.Name,
                TemplateId = templateId,
                TotalMethods = methodsToRun.Count,
                SuccessfulMethods = results.Count(item => item.Status.Equals("Succeeded", StringComparison.OrdinalIgnoreCase)),
                FailedMethods = results.Count(item => item.Status.Equals("Failed", StringComparison.OrdinalIgnoreCase)),
                AverageDurationMs = results.Count == 0 ? 0 : results.Average(item => item.DurationMs),
                Comparisons = comparisonRows,
                Results = results
            };
        }

        private static object? CreateDefaultValue(Type type)
        {
            if (type == typeof(string))
            {
                return string.Empty;
            }

            if (type.IsValueType)
            {
                return Activator.CreateInstance(type);
            }

            return null;
        }

        private static object? CreateTargetInstance(Type type)
        {
            if (type.IsAbstract || type.IsInterface)
            {
                return null;
            }

            return Activator.CreateInstance(type);
        }

        private static string BuildGeneratedBenchmarkSourceForTemplate(string targetTypeName, IReadOnlyList<DiscoveredMethodDto> methods, string templateId)
        {
            if (methods.Count == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();
            builder.AppendLine("using BenchmarkDotNet.Attributes;");
            builder.AppendLine("using System.Reflection;");
            builder.AppendLine();
            builder.AppendLine("namespace BenchmarkComparison.Generated;");
            builder.AppendLine();
            builder.AppendLine("[MemoryDiagnoser]");
            builder.AppendLine("[SimpleJob]");
            builder.AppendLine("public class GeneratedBenchmark");
            builder.AppendLine("{");
            builder.AppendLine($"    private readonly Type _targetType = typeof({targetTypeName});");
            builder.AppendLine("    private readonly object? _instance;");
            builder.AppendLine();
            builder.AppendLine("    public GeneratedBenchmark()");
            builder.AppendLine("    {");
            builder.AppendLine("        _instance = CreateTarget();");
            builder.AppendLine("    }");
            builder.AppendLine();
            builder.AppendLine("    private object? CreateTarget()");
            builder.AppendLine("    {");
            builder.AppendLine("        if (_targetType.IsAbstract || _targetType.IsInterface || (_targetType.IsSealed && _targetType.IsAbstract))");
            builder.AppendLine("        {");
            builder.AppendLine("            return null;");
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        return Activator.CreateInstance(_targetType);");
            builder.AppendLine("    }");
            builder.AppendLine();

            foreach (var method in methods)
            {
                builder.AppendLine($"    [Benchmark(Description = \"{method.Name}\")]");
                builder.AppendLine($"    public void {method.Name}()");
                builder.AppendLine("    {");
                builder.AppendLine($"        var methodInfo = _targetType.GetMethod(\"{method.Name}\", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);");
                builder.AppendLine("        if (methodInfo is null)");
                builder.AppendLine("        {");
                builder.AppendLine("            return;");
                builder.AppendLine("        }");
                builder.AppendLine("        var instance = methodInfo.IsStatic ? null : _instance;");
                builder.AppendLine("        methodInfo.Invoke(instance, Array.Empty<object?>());");
                builder.AppendLine("    }");
                builder.AppendLine();
            }

            builder.AppendLine("}");

            return builder.ToString();
        }

        private static object? RunGeneratedBenchmarkDotNet(Type targetType, IReadOnlyList<DiscoveredMethodDto> methods, string templateId)
        {
            if (methods.Count == 0)
            {
                return null;
            }

            var source = BuildGeneratedBenchmarkSourceForTemplate(targetType.FullName ?? targetType.Name, methods, templateId);
            var references = GetCompilationReferences();
            var syntaxTree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(source);
            var compilation = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create(
                $"BenchmarkComparison.Generated.{templateId}",
                new[] { syntaxTree },
                references,
                new Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions(Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary));

            using var stream = new MemoryStream();
            var result = compilation.Emit(stream);
            if (!result.Success)
            {
                return null;
            }

            stream.Position = 0;
            var assembly = AssemblyLoadContext.Default.LoadFromStream(stream);
            var benchmarkType = assembly.GetType("BenchmarkComparison.Generated.GeneratedBenchmark");
            if (benchmarkType is null)
            {
                return null;
            }

            var runMethod = typeof(BenchmarkRunner).GetMethods(BindingFlags.Public | BindingFlags.Static)
                .FirstOrDefault(method => method.Name.Equals("Run", StringComparison.Ordinal) && method.IsGenericMethodDefinition && method.GetGenericArguments().Length == 1);

            if (runMethod is null)
            {
                return null;
            }

            return runMethod.MakeGenericMethod(benchmarkType).Invoke(null, Array.Empty<object?>());
        }

        private static List<Microsoft.CodeAnalysis.MetadataReference> GetCompilationReferences()
        {
            var references = new List<Microsoft.CodeAnalysis.MetadataReference>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Where(assembly => !assembly.IsDynamic && !string.IsNullOrWhiteSpace(assembly.Location))
                .Select(assembly => Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(assembly.Location));
            references.AddRange(assemblies);
            return references;
        }

        private static List<MethodTimingSample> MeasureMethod(MethodInfo methodInfo, object? instance, object?[] arguments, int iterations)
        {
            var samples = new List<MethodTimingSample>();
            for (var index = 0; index < iterations; index++)
            {
                var before = GC.GetAllocatedBytesForCurrentThread();
                var stopwatch = Stopwatch.StartNew();
                var invocationResult = methodInfo.IsStatic ? methodInfo.Invoke(null, arguments) : methodInfo.Invoke(instance, arguments);
                stopwatch.Stop();
                var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                samples.Add(new MethodTimingSample
                {
                    DurationMs = stopwatch.Elapsed.TotalMilliseconds,
                    AllocatedBytes = allocated
                });
            }

            return samples;
        }

        private static double CalculateMedian(IEnumerable<double> values)
        {
            var sorted = values.OrderBy(value => value).ToList();
            if (sorted.Count == 0)
            {
                return 0;
            }

            var mid = sorted.Count / 2;
            return sorted.Count % 2 == 0 ? (sorted[mid - 1] + sorted[mid]) / 2 : sorted[mid];
        }

        private sealed class MethodTimingSample
        {
            public double DurationMs { get; init; }

            public long AllocatedBytes { get; init; }
        }
    }

    /// <summary>
    /// Produces a simple textual summary from benchmark execution results.
    /// </summary>
    public sealed class BenchmarkResultAnalysisService : IBenchmarkResultAnalysisService
    {
        public string Analyze(BenchmarkExecutionResultDto result)
        {
            return $"Executed {result.TotalMethods} methods for {result.TargetTypeName}. Success: {result.SuccessfulMethods}; Failures: {result.FailedMethods}; Average duration: {result.AverageDurationMs:F2} ms.";
        }
    }
}
