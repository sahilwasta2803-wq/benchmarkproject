---
name: .NET Development Instructions
description: Specific guidelines for .NET and C# development in this project
applyTo: "**/*.cs"
---

# .NET Development Instructions

## C# Language Features

- Use nullable reference types consistently
- Prefer clear, modern C# patterns and keep code idiomatic
- Use `record` types, target-typed `new()`, and pattern matching where they improve clarity
- Keep initialization and nullability explicit

## Performance Considerations

- Use BenchmarkDotNet to compare alternative implementations
- Run benchmarks in Release mode for representative measurements
- Include `[MemoryDiagnoser]` when allocation behavior matters
- Keep benchmark setup lightweight and avoid measuring setup overhead
- Prefer realistic inputs over synthetic micro-benchmarks unless the case is specifically targeted

## ASP.NET Core Guidance

- Keep controllers thin and delegate to services
- Use dependency injection for dependencies and avoid manual composition in business logic
- Use clear routing and response handling patterns
- Keep API contracts and models simple and explicit

## Project Configuration

- Keep target framework compatible with the project runtime
- Enable nullable reference types and implicit usings when appropriate
- Keep dependencies current and avoid unnecessary libraries

## Testing and Validation

- Validate input parameters and handle edge cases explicitly
- Keep benchmark and test code separate from production logic where practical
- Re-run build and tests after modifying benchmark-related code

## Code Review Checklist

- [ ] Public members are documented where needed
- [ ] Naming and structure follow the project conventions
- [ ] Input validation and error handling are appropriate
- [ ] Performance-sensitive paths are considered
- [ ] Benchmark changes do not alter production behavior unexpectedly
