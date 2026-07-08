---
name: General Development Instructions
description: General guidelines for .NET and ASP.NET Core development in this project
applyTo: "**/*.cs"
---

# General Development Instructions

## Project Overview

This project can be a web API, service layer, or shared library. The benchmark agent should help evaluate and improve performance across the codebase without being tied to a single domain.

## Code Quality Standards

- All public methods should include XML documentation where appropriate
- Use clear naming and keep classes focused on a single responsibility
- Preserve existing behavior when adding or updating benchmarks
- Prefer small, isolated changes and avoid modifying business logic for benchmarking purposes

## Architecture Awareness

- Support services, repositories, validators, helper classes, extension methods, and other reusable components
- Use dependency injection and keep the codebase easy to test and extend
- Respect existing project structure and conventions

## Benchmarking Expectations

- Generate or update BenchmarkDotNet benchmarks for comparable implementations
- Use realistic input values and deterministic setup
- Run benchmarks in Release mode when measuring performance
- Preserve existing benchmark files unless an update is explicitly requested

## ASP.NET Core Standards

- Use dependency injection for service registration
- Configure middleware and routing in the normal ASP.NET Core style
- Return clear responses from controllers and services
- Keep nullable reference types enabled and avoid unsafe null handling

## Common Commands

```bash
dotnet build
dotnet test
dotnet run
dotnet run --benchmark
```
