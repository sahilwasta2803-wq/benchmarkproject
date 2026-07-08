# BenchmarkAgent NuGet packaging notes

This project is structured so it can later be packaged as a reusable NuGet package.

## Package installation guidance

### Public NuGet feed
```bash
dotnet add package BenchmarkAgent --version 1.0.0
```

### Private feed
```bash
dotnet nuget add source https://your-feed.example/v3/index.json --name private-feed
```

### Azure Artifacts
```bash
dotnet nuget add source https://pkgs.dev.azure.com/<org>/<project>/_packaging/<feed>/nuget/v3/index.json --name azure-artifacts
```

### GitHub Packages
```bash
dotnet nuget add source https://nuget.pkg.github.com/<owner>/index.json --name github-packages
```

## Configuration example
```json
{
  "BenchmarkAgent": {
    "Enabled": true,
    "PackageId": "BenchmarkAgent",
    "Version": "1.0.0",
    "PackageSource": "NuGet",
    "FeedUrl": "",
    "Username": "",
    "Token": "",
    "AllowPrerelease": false,
    "AdditionalSources": []
  }
}
```

## Registration example
```csharp
builder.Services.AddBenchmarkAgent(builder.Configuration);
```
