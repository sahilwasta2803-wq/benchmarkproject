---
name: Generate Benchmark
description: Automatically generate BenchmarkDotNet code for MathService implementations
agents:
  - "Benchmark Agent"
keywords: ["benchmark", "generate", "benchmarkdotnet", "performance"]
---

# /benchmark-generate

Automatically generates BenchmarkDotNet benchmark methods for all mathematical operation pairs in MathService.

## What It Does

The **[Benchmark Agent](./../agents/benchmark.agent.md)** will:
1. Read `Services/MathService.cs` to detect all implementations
2. Identify implementation pairs (V1/V2, Recursive/Iterative, Basic/Optimized, etc.)
3. Generate benchmark methods for each pair in `Benchmarks/MathBenchmark.cs`
4. Apply proper BenchmarkDotNet attributes and XML documentation
5. Select realistic test inputs for each operation
6. Organize code with `#region` blocks
7. Preserve existing benchmarks

## Usage

Simply type:
```
/benchmark-generate
```

No additional instructions needed. The agent handles everything automatically.
