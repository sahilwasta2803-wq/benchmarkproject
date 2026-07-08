# BenchmarkComparison

A reusable ASP.NET Core benchmark framework that can discover and describe public methods for any target type without hardcoding math-specific implementations.

## Project Structure

```
BenchmarkComparison/
├── Controllers/
│   ├── BenchmarkController.cs
│   └── MathController.cs
├── Services/
│   ├── BenchmarkServices.cs
│   └── MathService.cs
├── Repositories/
│   └── BenchmarkTemplateRepository.cs
├── DTOs/
│   └── BenchmarkDtos.cs
├── Models/
│   └── BenchmarkModels.cs
├── Validators/
│   └── BenchmarkRequestValidator.cs
├── Mapping/
│   └── BenchmarkMapper.cs
├── Extensions/
│   └── ServiceCollectionExtensions.cs
├── Benchmarks/
│   └── MathBenchmark.cs
├── Templates/
│   └── README.md
└── Helpers/
    └── TypeNameHelper.cs
```

## Framework Capabilities

The new framework supports:

- Reflection-based method discovery for any public instance type
- Generic benchmark plan generation
- Generic execution of discovered methods
- Result analysis summaries
- Swagger-enabled API endpoints

## API Endpoints

The framework is exposed from the generic benchmark controller under `/api/benchmark`:

- `POST /api/benchmark/discover`
- `POST /api/benchmark/plan`
- `POST /api/benchmark/execute`
- `POST /api/benchmark/analyze`

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

Swagger is available at `/swagger` when the app is running.
