using Microsoft.AspNetCore.Mvc;
using BenchmarkComparison.Services;

namespace BenchmarkComparison.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BenchmarkController : ControllerBase
    {
        private readonly MathService _mathService;

        public BenchmarkController(MathService mathService)
        {
            _mathService = mathService;
        }

        /// <summary>
        /// Benchmarks all addition implementations.
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <returns>Results from AddV1 and AddV2 implementations</returns>
        [HttpGet("add")]
        public ActionResult<BenchmarkResult> BenchmarkAdd(double a, double b)
        {
            var implementations = new List<Implementation>
            {
                new Implementation
                {
                    Name = "AddV1",
                    Result = _mathService.AddV1(a, b).ToString()
                },
                new Implementation
                {
                    Name = "AddV2",
                    Result = _mathService.AddV2(a, b).ToString()
                }
            };

            return Ok(new BenchmarkResult
            {
                Operation = "Addition",
                Implementations = implementations
            });
        }

        /// <summary>
        /// Benchmarks all factorial implementations.
        /// </summary>
        /// <param name="n">Non-negative integer</param>
        /// <returns>Results from FactorialRecursive and FactorialIterative implementations</returns>
        [HttpGet("factorial")]
        public ActionResult<BenchmarkResult> BenchmarkFactorial(int n)
        {
            var implementations = new List<Implementation>
            {
                new Implementation
                {
                    Name = "FactorialRecursive",
                    Result = _mathService.FactorialRecursive(n).ToString()
                },
                new Implementation
                {
                    Name = "FactorialIterative",
                    Result = _mathService.FactorialIterative(n).ToString()
                }
            };

            return Ok(new BenchmarkResult
            {
                Operation = "Factorial",
                Implementations = implementations
            });
        }

        /// <summary>
        /// Benchmarks all prime checking implementations.
        /// </summary>
        /// <param name="n">Integer to check</param>
        /// <returns>Results from IsPrimeBasic and IsPrimeOptimized implementations</returns>
        [HttpGet("prime")]
        public ActionResult<BenchmarkResult> BenchmarkPrime(int n)
        {
            var implementations = new List<Implementation>
            {
                new Implementation
                {
                    Name = "IsPrimeBasic",
                    Result = _mathService.IsPrimeBasic(n).ToString()
                },
                new Implementation
                {
                    Name = "IsPrimeOptimized",
                    Result = _mathService.IsPrimeOptimized(n).ToString()
                }
            };

            return Ok(new BenchmarkResult
            {
                Operation = "Prime Check",
                Implementations = implementations
            });
        }

        /// <summary>
        /// Benchmarks all power calculation implementations.
        /// </summary>
        /// <param name="baseValue">Base number</param>
        /// <param name="exponent">Exponent</param>
        /// <returns>Results from PowerMath and PowerLoop implementations</returns>
        [HttpGet("power")]
        public ActionResult<BenchmarkResult> BenchmarkPower(double baseValue, int exponent)
        {
            var implementations = new List<Implementation>
            {
                new Implementation
                {
                    Name = "PowerMath",
                    Result = _mathService.PowerMath(baseValue, exponent).ToString()
                },
                new Implementation
                {
                    Name = "PowerLoop",
                    Result = _mathService.PowerLoop(baseValue, exponent).ToString()
                }
            };

            return Ok(new BenchmarkResult
            {
                Operation = "Power Calculation",
                Implementations = implementations
            });
        }
    }

    /// <summary>
    /// Represents the result of a benchmark operation.
    /// </summary>
    public class BenchmarkResult
    {
        /// <summary>
        /// Name of the operation being benchmarked.
        /// </summary>
        public string Operation { get; set; } = string.Empty;

        /// <summary>
        /// List of implementations and their results.
        /// </summary>
        public List<Implementation> Implementations { get; set; } = new();
    }

    /// <summary>
    /// Represents a single implementation result.
    /// </summary>
    public class Implementation
    {
        /// <summary>
        /// Name of the implementation.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Result from the implementation.
        /// </summary>
        public string Result { get; set; } = string.Empty;
    }
}
