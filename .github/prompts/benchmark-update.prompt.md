---
name: Update Benchmark
description: Detect newly added implementations and automatically update MathBenchmark.cs
agents:
  - "Benchmark Agent"
keywords: ["benchmark", "update", "detect", "new implementations"]
---

# /benchmark-update

Automatically detects newly added mathematical implementations and updates the benchmark harness.

## What It Does

The **[Benchmark Agent](./../agents/benchmark.agent.md)** will:
1. Read `Services/MathService.cs` to find all public methods
2. Compare against existing benchmarks in `Benchmarks/MathBenchmark.cs`
3. Identify missing benchmarks for new implementations
4. Generate benchmark methods for newly detected implementation pairs
5. Preserve all existing benchmarks
6. Maintain code structure and organization
7. Report coverage status

## Usage

Simply type:
```
/benchmark-update
```

No additional instructions needed. The agent automatically detects changes and updates accordingly.
