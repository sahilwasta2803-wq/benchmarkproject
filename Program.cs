using BenchmarkDotNet.Running;
using BenchmarkComparison.Services;
using BenchmarkComparison.Benchmarks;

// Check if benchmarks should be run
if (args.Length > 0 && args[0] == "--benchmark")
{
    // Run BenchmarkDotNet suite in Release mode
    var summary = BenchmarkRunner.Run<MathBenchmark>();
    return;
}

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddScoped<MathService>();

// Add Swagger/OpenAPI documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
