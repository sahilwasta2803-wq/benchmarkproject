---
name: Generate Benchmark
description: Generate BenchmarkDotNet benchmarks for comparable implementations in the current project
agents:
  - "Benchmark Agent"
keywords: ["benchmark", "generate", "benchmarkdotnet", "performance"]
---

# /benchmark-generate

Automatically creates or updates BenchmarkDotNet benchmarks for comparable implementations in the project.

## What It Does

The **[Benchmark Agent](./../agents/benchmark.agent.md)** will:
1. Discover candidate methods from services, repositories, validators, helpers, or extension classes
2. Identify comparable implementations or alternative approaches
3. Create or update benchmark methods in the benchmark suite
4. Apply BenchmarkDotNet attributes and clear documentation
5. Use realistic inputs and preserve existing benchmark behavior
6. Validate that the benchmark code still compiles

## Usage

Type:
```
/benchmark-generate
```

The agent will handle the rest automatically.
