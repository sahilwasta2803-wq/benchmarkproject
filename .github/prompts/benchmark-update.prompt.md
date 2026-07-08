---
name: Update Benchmark
description: Detect newly added implementations and update the benchmark suite
agents:
  - "Benchmark Agent"
keywords: ["benchmark", "update", "detect", "new implementations"]
---

# /benchmark-update

Automatically detects newly added implementations and updates the benchmark harness accordingly.

## What It Does

The **[Benchmark Agent](./../agents/benchmark.agent.md)** will:
1. Inspect the current project for new or changed candidate methods
2. Compare them with the existing benchmark suite
3. Identify missing benchmarks for new implementations
4. Add or adjust benchmark methods while preserving existing ones
5. Keep the structure and naming consistent
6. Report what was added or changed

## Usage

Type:
```
/benchmark-update
```

The agent will update the benchmarks automatically.
