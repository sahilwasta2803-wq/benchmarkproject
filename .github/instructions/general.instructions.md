---
name: General Development Instructions
description: General guidelines for development in the BenchmarkComparison project
applyTo: "**/*.cs"
---

# General Development Instructions for BenchmarkComparison

## Project Overview

BenchmarkComparison is an ASP.NET Core Web API project designed to benchmark different implementations of mathematical operations using BenchmarkDotNet.

## Code Quality Standards

### Documentation
- All public methods must include XML documentation comments
- Use `<summary>`, `<param>`, `<returns>`, and `<exception>` tags
- Provide clear, concise descriptions of functionality

### Naming Conventions
- Use PascalCase for class and method names
- Use camelCase for local variables and parameters
- Use UPPER_SNAKE_CASE for constants
- Prefix private fields with underscore: `_fieldName`

### Error Handling
- Validate input parameters at method entry
- Throw `ArgumentException` for invalid inputs with descriptive messages
- Provide clear exception documentation

### Code Organization
- Keep classes focused and single-responsibility
- Maximum 400 lines per class file
- Group related methods using `#region` and `#endregion`

## Project Structure

```
BenchmarkComparison/
├── Controllers/       # API endpoints
├── Services/          # Business logic (MathService)
├── Benchmarks/        # BenchmarkDotNet harness
├── Program.cs         # Application entry point
└── .github/           # Copilot customization
```

## ASP.NET Core Standards

- Use dependency injection for service registration
- Configure Swagger/OpenAPI for API documentation
- Use `[HttpGet]`, `[HttpPost]` attributes for route mapping
- Return `ActionResult<T>` from controller methods
- Enable nullable reference types: `<Nullable>enable</Nullable>`

## Common Operations

### Running the Application
```bash
dotnet run
```

### Running Benchmarks
```bash
dotnet run --benchmark
```

### Building the Project
```bash
dotnet build
```
