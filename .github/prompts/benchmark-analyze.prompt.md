---
name: Analyze Benchmark
description: Automatically run benchmarks, analyze results, and recommend the fastest implementation
agents:
  - "Benchmark Agent"
keywords: ["benchmark", "analyze", "results", "recommend", "performance"]
---

# /benchmark-analyze

Automatically runs BenchmarkDotNet suite, analyzes results, and recommends the fastest implementations.

## What It Does

The **[Benchmark Agent](./../agents/benchmark.agent.md)** will:
1. Execute: `dotnet run --benchmark` (Release mode)
2. Parse BenchmarkDotNet output and metrics
3. Compare execution times between implementation pairs
4. Analyze memory allocation patterns (Gen0, Gen1, Gen2)
5. Calculate performance ratios and efficiency differences
6. Identify the fastest implementation in each operation
7. Provide expert recommendations with data-driven justification
8. Suggest optimization opportunities

## Usage

Simply type:
```
/benchmark-analyze
```

No additional instructions needed. The agent automatically runs benchmarks and generates recommendations.
