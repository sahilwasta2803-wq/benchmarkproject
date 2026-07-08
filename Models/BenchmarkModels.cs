namespace BenchmarkComparison.Models
{
    /// <summary>
    /// Describes a reusable benchmark template that the framework can apply to a target type.
    /// </summary>
    public sealed class BenchmarkTemplateDefinition
    {
        public string Id { get; init; } = string.Empty;

        public string Name { get; init; } = string.Empty;

        public string Description { get; init; } = string.Empty;

        public string Category { get; init; } = string.Empty;
    }

    /// <summary>
    /// Represents the validation outcome for a benchmark request.
    /// </summary>
    public sealed class ValidationResult
    {
        public bool IsValid { get; init; }

        public List<string> Errors { get; init; } = new();
    }

    /// <summary>
    /// A lightweight representation of a benchmark definition that can be expanded later.
    /// </summary>
    public sealed class BenchmarkDefinition
    {
        public string Name { get; init; } = string.Empty;

        public string Description { get; init; } = string.Empty;

        public string? TargetTypeName { get; init; }

        public string? MethodName { get; init; }
    }
}
