---
name: Analyze Benchmark
description: Run benchmarks, analyze results, and recommend the best implementation
agents:
  - "Benchmark Agent"
keywords: ["benchmark", "analyze", "results", "recommend", "performance"]
---

# /benchmark-analyze

Runs the benchmark suite, analyzes the results, and recommends the best-performing implementation.

## What It Does

The **[Benchmark Agent](./../agents/benchmark.agent.md)** will:
1. Run the benchmark suite in Release mode
2. Review BenchmarkDotNet metrics such as mean, stddev, and allocations
3. Compare implementations and identify the fastest or most efficient option
4. Highlight memory and allocation tradeoffs
5. Recommend specific optimization opportunities with evidence

## Usage

Type:
```
/benchmark-analyze
```

The agent will analyze the benchmark output and summarize the findings.
