namespace BenchmarkComparison.DTOs
{
    /// <summary>
    /// Request payload used to discover methods or generate benchmark plans for a target type.
    /// </summary>
    public sealed class BenchmarkRequestDto
    {
        public string? TargetTypeName { get; init; }

        public string? AssemblyName { get; init; }

        public string? MethodName { get; init; }

        public string? TemplateId { get; init; }

        public List<string> SelectedMethodNames { get; init; } = new();

        public Dictionary<string, object?> Arguments { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Represents a discovered public instance method.
    /// </summary>
    public sealed class DiscoveredMethodDto
    {
        public string Name { get; init; } = string.Empty;

        public string Signature { get; init; } = string.Empty;

        public string ReturnType { get; init; } = string.Empty;

        public string DeclaringType { get; init; } = string.Empty;

        public bool IsStatic { get; init; }

        public List<MethodParameterDto> Parameters { get; init; } = new();
    }

    /// <summary>
    /// Represents a parameter for a discovered method.
    /// </summary>
    public sealed class MethodParameterDto
    {
        public string Name { get; init; } = string.Empty;

        public string Type { get; init; } = string.Empty;

        public bool HasDefaultValue { get; init; }
    }

    /// <summary>
    /// Response payload returned for method discovery requests.
    /// </summary>
    public sealed class BenchmarkDiscoveryResponseDto
    {
        public string TargetTypeName { get; init; } = string.Empty;

        public int DiscoveredMethodCount { get; init; }

        public List<DiscoveredMethodDto> Methods { get; init; } = new();
    }

    /// <summary>
    /// A generated benchmark plan used by the framework.
    /// </summary>
    public sealed class BenchmarkPlanDto
    {
        public string TemplateId { get; init; } = "default";

        public string TemplateName { get; init; } = string.Empty;

        public string Description { get; init; } = string.Empty;

        public List<BenchmarkMethodDto> Methods { get; init; } = new();

        public string GeneratedSource { get; init; } = string.Empty;
    }

    /// <summary>
    /// A method entry in a generated benchmark plan.
    /// </summary>
    public sealed class BenchmarkMethodDto
    {
        public string Name { get; init; } = string.Empty;

        public string Signature { get; init; } = string.Empty;

        public string ReturnType { get; init; } = string.Empty;

        public List<MethodParameterDto> Parameters { get; init; } = new();
    }

    /// <summary>
    /// Execution result payload produced by the execution service.
    /// </summary>
    public sealed class BenchmarkExecutionResultDto
    {
        public string TargetTypeName { get; init; } = string.Empty;

        public string TemplateId { get; init; } = "default";

        public int TotalMethods { get; init; }

        public int SuccessfulMethods { get; init; }

        public int FailedMethods { get; init; }

        public double AverageDurationMs { get; init; }

        public List<BenchmarkComparisonRowDto> Comparisons { get; init; } = new();

        public List<ExecutionResultItemDto> Results { get; init; } = new();
    }

    /// <summary>
    /// A single execution record for a discovered method.
    /// </summary>
    public sealed class ExecutionResultItemDto
    {
        public string Name { get; init; } = string.Empty;

        public string Status { get; init; } = string.Empty;

        public double DurationMs { get; init; }

        public string? Result { get; init; }

        public string? Error { get; init; }
    }

    /// <summary>
    /// A row used to compare two or more benchmark candidates.
    /// </summary>
    public sealed class BenchmarkComparisonRowDto
    {
        public string MethodName { get; init; } = string.Empty;

        public double Mean { get; init; }

        public double Median { get; init; }

        public double StdDev { get; init; }

        public double Error { get; init; }

        public double AllocatedMemoryBytes { get; init; }

        public int Rank { get; init; }

        public double Ratio { get; init; }
    }
}
