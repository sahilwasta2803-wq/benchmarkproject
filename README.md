# BenchmarkComparison

An ASP.NET Core Web API project designed to benchmark different implementations of common mathematical operations.

## Project Structure

```
BenchmarkComparison/
├── Controllers/          # API Controllers
│   └── MathController.cs # Endpoints for mathematical operations
├── Services/            # Business logic and service layer
│   └── MathService.cs   # Math operations with multiple implementations
├── Benchmarks/          # Benchmark.NET test harness (future)
├── Program.cs           # Application configuration
├── BenchmarkComparison.csproj
└── README.md            # This file
```

## MathService Operations

The `MathService` class provides mathematical operations with multiple implementations for performance comparison:

### Addition
- `AddV1(double a, double b)` - Version 1
- `AddV2(double a, double b)` - Version 2

### Factorial
- `FactorialRecursive(int n)` - Recursive implementation
- `FactorialIterative(int n)` - Iterative implementation

### Prime Check
- `IsPrimeBasic(int n)` - Basic approach (checks all numbers)
- `IsPrimeOptimized(int n)` - Optimized approach (checks up to √n)

### Power Calculation
- `PowerMath(double baseValue, double exponent)` - Using Math.Pow
- `PowerLoop(double baseValue, int exponent)` - Loop-based multiplication

## API Endpoints

All endpoints are available through the `MathController` under `/api/math`:

- `GET /api/math/add-v1?a=5&b=3`
- `GET /api/math/add-v2?a=5&b=3`
- `GET /api/math/factorial-recursive/5`
- `GET /api/math/factorial-iterative/5`
- `GET /api/math/is-prime-basic/17`
- `GET /api/math/is-prime-optimized/17`
- `GET /api/math/power-math?baseValue=2&exponent=10`
- `GET /api/math/power-loop?baseValue=2&exponent=10`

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

The application will start on `https://localhost:5001` (or `http://localhost:5000`).

### Swagger UI
Navigate to `https://localhost:5001/swagger` to access the Swagger UI and test the API endpoints.

## Adding Benchmarks

Create benchmark classes in the `Benchmarks/` folder using BenchmarkDotNet. Each operation pair can be benchmarked to compare performance.

## Code Quality

- **XML Documentation**: All methods include XML documentation comments for IDE IntelliSense support
- **Exception Handling**: Appropriate validation and exception handling for invalid inputs
- **Null Safety**: C# nullable reference types enabled for safer code
- **Production-Ready**: Clean architecture following ASP.NET Core best practices
