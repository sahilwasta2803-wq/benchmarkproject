using BenchmarkComparison.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddBenchmarkAgent(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
