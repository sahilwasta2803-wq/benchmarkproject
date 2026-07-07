using Microsoft.AspNetCore.Mvc;
using BenchmarkComparison.Services;

namespace BenchmarkComparison.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MathController : ControllerBase
    {
        private readonly MathService _mathService;

        public MathController(MathService mathService)
        {
            _mathService = mathService;
        }

        /// <summary>
        /// Gets the result of addition operation (Version 1).
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <returns>Sum of a and b</returns>
        [HttpGet("add-v1")]
        public ActionResult<double> AddV1(double a, double b)
        {
            return Ok(_mathService.AddV1(a, b));
        }

        /// <summary>
        /// Gets the result of addition operation (Version 2).
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <returns>Sum of a and b</returns>
        [HttpGet("add-v2")]
        public ActionResult<double> AddV2(double a, double b)
        {
            return Ok(_mathService.AddV2(a, b));
        }

        /// <summary>
        /// Gets the factorial of a number using recursive approach.
        /// </summary>
        /// <param name="n">Non-negative integer</param>
        /// <returns>Factorial of n</returns>
        [HttpGet("factorial-recursive/{n}")]
        public ActionResult<long> FactorialRecursive(int n)
        {
            return Ok(_mathService.FactorialRecursive(n));
        }

        /// <summary>
        /// Gets the factorial of a number using iterative approach.
        /// </summary>
        /// <param name="n">Non-negative integer</param>
        /// <returns>Factorial of n</returns>
        [HttpGet("factorial-iterative/{n}")]
        public ActionResult<long> FactorialIterative(int n)
        {
            return Ok(_mathService.FactorialIterative(n));
        }

        /// <summary>
        /// Checks if a number is prime using basic approach.
        /// </summary>
        /// <param name="n">Integer to check</param>
        /// <returns>True if prime, false otherwise</returns>
        [HttpGet("is-prime-basic/{n}")]
        public ActionResult<bool> IsPrimeBasic(int n)
        {
            return Ok(_mathService.IsPrimeBasic(n));
        }

        /// <summary>
        /// Checks if a number is prime using optimized approach.
        /// </summary>
        /// <param name="n">Integer to check</param>
        /// <returns>True if prime, false otherwise</returns>
        [HttpGet("is-prime-optimized/{n}")]
        public ActionResult<bool> IsPrimeOptimized(int n)
        {
            return Ok(_mathService.IsPrimeOptimized(n));
        }

        /// <summary>
        /// Calculates power using Math.Pow.
        /// </summary>
        /// <param name="baseValue">Base number</param>
        /// <param name="exponent">Exponent</param>
        /// <returns>Result of baseValue raised to the power of exponent</returns>
        [HttpGet("power-math")]
        public ActionResult<double> PowerMath(double baseValue, double exponent)
        {
            return Ok(_mathService.PowerMath(baseValue, exponent));
        }

        /// <summary>
        /// Calculates power using loop-based multiplication.
        /// </summary>
        /// <param name="baseValue">Base number</param>
        /// <param name="exponent">Exponent</param>
        /// <returns>Result of baseValue raised to the power of exponent</returns>
        [HttpGet("power-loop")]
        public ActionResult<double> PowerLoop(double baseValue, int exponent)
        {
            return Ok(_mathService.PowerLoop(baseValue, exponent));
        }
    }
}
