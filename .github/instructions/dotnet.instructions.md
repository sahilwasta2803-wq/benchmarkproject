---
name: .NET Development Instructions
description: Specific guidelines for .NET and C# development in BenchmarkComparison
applyTo: "**/*.cs"
---

# .NET Development Instructions for BenchmarkComparison

## C# Language Features

### Nullable Reference Types
- Project has nullable reference types enabled
- Use `string` for non-nullable, `string?` for nullable
- Initialize properties or use `= null!` for backing fields
- Use null-coalescing operator `??` and `??=` when appropriate

### Modern C# Patterns
- Use top-level statements in Program.cs (C# 10+)
- Use implicit `using` statements (global imports)
- Use record types for data transfer objects when beneficial
- Use target-typed `new()` expressions where appropriate

## Performance Considerations

### Benchmarking Best Practices
- Use BenchmarkDotNet for performance comparisons
- Always run benchmarks in Release mode
- Include `[MemoryDiagnoser]` for memory allocation tracking
- Use realistic input values that simulate production scenarios
- Benchmark both time and memory consumption

### Code Efficiency
- Avoid unnecessary allocations in hot paths
- Prefer iterative approaches over recursive for large datasets
- Cache computed values when beneficial
- Use `Math.Sqrt()` for optimized calculations (e.g., prime checking)

## ASP.NET Core Web API Guidelines

### Controllers
- Inherit from `ControllerBase` (not `Controller`)
- Use attribute routing: `[Route("api/[controller]")]`
- Use `[HttpGet]`, `[HttpPost]`, etc. for method routing
- Return `ActionResult<T>` for better error handling
- Include XML documentation for all public methods

### Dependency Injection
- Register services in Program.cs using `builder.Services`
- Use `AddScoped<T>()` for per-request services
- Use `AddSingleton<T>()` for application-wide singletons
- Use constructor injection in controllers

### Response Handling
- Return `Ok()` for successful operations
- Use `BadRequest()` for validation failures
- Use `NotFound()` for missing resources
- Always specify return types with `ActionResult<T>`

## Project Configuration

### .csproj File
- Target .NET 8.0 or later
- Enable implicit usings: `<ImplicitUsings>enable</ImplicitUsings>`
- Enable nullable reference types: `<Nullable>enable</Nullable>`
- Keep NuGet package versions up-to-date

### Program.cs Configuration
- Configure services before building the app
- Configure middleware in the HTTP request pipeline
- Use appropriate app.Use* extensions for middleware
- Support benchmarking via command-line arguments

## NuGet Dependencies

### Current Dependencies
- **Swashbuckle.AspNetCore**: API documentation and Swagger UI
- **BenchmarkDotNet**: Performance benchmarking framework

### Best Practices
- Use stable versions for production code
- Keep dependencies updated regularly
- Review package licenses before adding
- Minimize external dependencies when possible

## Testing and Validation

### Input Validation
- Validate all method parameters
- Use guard clauses for early returns
- Provide descriptive exception messages
- Include parameter validation in XML documentation

### Mathematical Operations
- Handle edge cases (n=0, n=1, negative values)
- Consider integer overflow for factorial operations
- Use appropriate return types (long for large numbers, double for decimals)
- Document value ranges and constraints

## Code Review Checklist

- [ ] All public members have XML documentation
- [ ] Code follows naming conventions
- [ ] Input validation is present
- [ ] Exception handling is appropriate
- [ ] No hardcoded magic values without explanation
- [ ] Performance considerations are documented
- [ ] Tests/benchmarks are included where appropriate
