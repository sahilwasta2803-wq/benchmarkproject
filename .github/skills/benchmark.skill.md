---
name: benchmark
description: Skill for generating, updating, and analyzing benchmarks in the BenchmarkComparison project
---

# Benchmark Skill for BenchmarkComparison

## Overview

This skill provides specialized knowledge for working with BenchmarkDotNet benchmarks in the BenchmarkComparison project. It handles:

- Creating new benchmark methods
- Updating existing benchmark implementations
- Analyzing benchmark results and performance characteristics
- Maintaining benchmark best practices

## Related Instructions

- [General Development Instructions](./../instructions/general.instructions.md) - Project standards and guidelines
- [.NET Development Instructions](./../instructions/dotnet.instructions.md) - C# and ASP.NET Core best practices

## Benchmark Structure

### MathBenchmark Class Location
File: `Benchmarks/MathBenchmark.cs`

### Existing Benchmark Methods
```
Addition:
  - AddV1
  - AddV2

Factorial:
  - FactorialRecursive
  - FactorialIterative

Prime Checking:
  - IsPrimeBasic
  - IsPrimeOptimized

Power Calculation:
  - PowerMath
  - PowerLoop
```

### Benchmark Attributes

```csharp
[MemoryDiagnoser]           // Track memory allocations
[SimpleJob(warmupCount: 3, targetCount: 5)]  // 3 warmups, 5 target iterations
[RPlotExporter]             // Generate plot exports
[Benchmark(Description="")] // Mark methods for benchmarking
[GlobalSetup]               // Initialize shared resources
```

## Key Implementation Details

### Test Data / Inputs
- **Addition**: Double values (42.5, 37.3)
- **Factorial**: Small integer (15) to avoid overflow
- **Prime Checking**: Large prime number (104729) for realistic performance testing
- **Power Calculation**: Fractional base (2.5) with integer exponent (15)

### MathService Integration
- MathService is instantiated once per benchmark run using `[GlobalSetup]`
- All benchmark methods call MathService methods
- No modification to MathService is required for benchmarking

## Best Practices for Benchmarks

### DO
- Use realistic input values that match production scenarios
- Include `[MemoryDiagnoser]` to track allocations
- Run benchmarks in Release mode
- Document the purpose of each benchmark
- Use `[GlobalSetup]` for shared resources
- Provide descriptive benchmark descriptions

### DON'T
- Use hardcoded small inputs that don't reflect real usage
- Run benchmarks in Debug mode
- Allocate resources inside benchmark methods
- Create heavy objects in benchmark bodies
- Modify MathService for benchmarking purposes

## Benchmark Result Interpretation

### Metrics
- **Mean**: Average execution time
- **StdDev**: Standard deviation (consistency)
- **Gen0/Gen1/Gen2**: Garbage collection allocations
- **Allocated**: Total memory allocated

### Performance Analysis
- Compare Mean values between implementations
- Lower StdDev indicates more consistent performance
- Memory allocation differences reveal optimization opportunities
- Watch for GC allocations that may impact long-running scenarios

## Configuration in Program.cs

```csharp
if (args.Length > 0 && args[0] == "--benchmark")
{
    var summary = BenchmarkRunner.Run<MathBenchmark>();
    return;
}
```

Run benchmarks:
```bash
dotnet run --benchmark
```

## Common Benchmark Tasks

### Adding a New Benchmark Method

1. Identify the two implementations to compare in MathService
2. Add benchmark method to MathBenchmark class
3. Use appropriate test inputs
4. Include `[Benchmark]` attribute with descriptive description
5. Call both implementations if comparing different methods
6. Add XML documentation comment

### Updating Benchmark Inputs

1. Locate method in MathBenchmark.cs
2. Update hardcoded values to realistic inputs
3. Consider performance impact of input changes
4. Document rationale for input selection
5. Re-run benchmarks to establish new baseline

### Analyzing Results

1. Run: `dotnet run --benchmark`
2. Review Mean execution times
3. Compare memory allocations
4. Check GC collections
5. Document findings for comparison between V1/V2 implementations

## Project Dependencies

- **BenchmarkDotNet**: v0.13.2
- **.NET Target**: 8.0+

## File References

- Benchmark class: `Benchmarks/MathBenchmark.cs`
- Service class: `Services/MathService.cs`
- Configuration: `Program.cs`
- Project file: `BenchmarkComparison.csproj`
