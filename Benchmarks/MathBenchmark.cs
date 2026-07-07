using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using BenchmarkComparison.Services;

namespace BenchmarkComparison.Benchmarks
{
    /// <summary>
    /// Comprehensive benchmark suite for MathService implementations.
    /// Measures execution time and memory allocation for alternative implementations
    /// of common mathematical operations.
    /// </summary>
    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 3, targetCount: 5)]
    [RPlotExporter]
    public class MathBenchmark
    {
        private MathService _mathService = null!;

        [GlobalSetup]
        public void Setup()
        {
            _mathService = new MathService();
        }

        #region Addition Benchmarks

        /// <summary>
        /// Benchmarks the first addition implementation.
        /// </summary>
        [Benchmark(Description = "AddV1: Simple addition")]
        public double AddV1()
        {
            return _mathService.AddV1(42.5, 37.3);
        }

        /// <summary>
        /// Benchmarks the second addition implementation.
        /// </summary>
        [Benchmark(Description = "AddV2: Simple addition (alternative)")]
        public double AddV2()
        {
            return _mathService.AddV2(42.5, 37.3);
        }

        #endregion

        #region Factorial Benchmarks

        /// <summary>
        /// Benchmarks factorial calculation using recursive approach.
        /// </summary>
        [Benchmark(Description = "FactorialRecursive: Recursive factorial")]
        public long FactorialRecursive()
        {
            return _mathService.FactorialRecursive(15);
        }

        /// <summary>
        /// Benchmarks factorial calculation using iterative approach.
        /// </summary>
        [Benchmark(Description = "FactorialIterative: Iterative factorial")]
        public long FactorialIterative()
        {
            return _mathService.FactorialIterative(15);
        }

        #endregion

        #region Prime Checking Benchmarks

        /// <summary>
        /// Benchmarks prime checking using basic approach.
        /// </summary>
        [Benchmark(Description = "IsPrimeBasic: Basic prime check")]
        public bool IsPrimeBasic()
        {
            return _mathService.IsPrimeBasic(104729);
        }

        /// <summary>
        /// Benchmarks prime checking using optimized approach.
        /// </summary>
        [Benchmark(Description = "IsPrimeOptimized: Optimized prime check")]
        public bool IsPrimeOptimized()
        {
            return _mathService.IsPrimeOptimized(104729);
        }

        #endregion

        #region Power Calculation Benchmarks

        /// <summary>
        /// Benchmarks power calculation using Math.Pow.
        /// </summary>
        [Benchmark(Description = "PowerMath: Math.Pow implementation")]
        public double PowerMath()
        {
            return _mathService.PowerMath(2.5, 15.0);
        }

        /// <summary>
        /// Benchmarks power calculation using loop-based multiplication.
        /// </summary>
        [Benchmark(Description = "PowerLoop: Loop-based power calculation")]
        public double PowerLoop()
        {
            return _mathService.PowerLoop(2.5, 15);
        }

        #endregion
    }
}
