---
name: benchmark
description: Generic skill for generating, updating, and analyzing benchmarks in any .NET or ASP.NET Core project
---

# Benchmark Skill

## Overview

This skill provides guidance for working with BenchmarkDotNet in a generic project. It covers:

- Creating benchmark methods for comparable implementations
- Updating existing benchmarks as code evolves
- Analyzing runtime and allocation results
- Recommending optimizations with evidence

## Related Instructions

- General development guidance: .github/instructions/general.instructions.md
- .NET guidance: .github/instructions/dotnet.instructions.md

## Benchmark Structure

- Place benchmark classes under Benchmarks/ or a similar benchmark-focused folder
- Use one benchmark class per logical area or target type when practical
- Keep benchmark setup and input generation explicit and deterministic

## Common Benchmark Attributes

```csharp
[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, targetCount: 5)]
[Benchmark(Description = "")]
[GlobalSetup]
```

## Target Types to Support

- Services
- Repositories
- Validators
- Helper classes
- Extension methods
- Utility classes

## Best Practices

### Do
- Use realistic inputs that represent production scenarios
- Include memory diagnostics when allocation matters
- Run benchmarks in Release mode
- Keep benchmark methods focused and readable
- Document why a benchmark exists and what it compares

### Do Not
- Modify business logic only to support a benchmark
- Overfit benchmark inputs to a single synthetic case
- Benchmark code that allocates large objects inside the measured method unless intentional
- Ignore memory or allocation regressions

## Result Interpretation

- Mean: average execution time
- StdDev: stability across runs
- Gen0/Gen1/Gen2: GC pressure
- Allocated: total bytes allocated per operation

## Typical Workflow

1. Discover methods or implementations to compare
2. Create or update the benchmark harness
3. Run the benchmark suite
4. Compare the results and recommend the best option

## Files to Review

- Benchmarks/*
- Services/*
- Repositories/*
- Validators/*
- Extensions/*
- Helpers/*
- Program.cs
