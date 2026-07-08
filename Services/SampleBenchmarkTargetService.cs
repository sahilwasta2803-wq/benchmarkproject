namespace BenchmarkComparison.Services
{
    /// <summary>
    /// Sample service used by the framework tests and demos.
    /// </summary>
    public sealed class SampleBenchmarkTargetService
    {
        public int GetValue(int input)
        {
            return input * 2;
        }

        public string FormatValue(int input)
        {
            return $"value:{input}";
        }
    }
}
