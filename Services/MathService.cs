namespace BenchmarkComparison.Services
{
    /// <summary>
    /// Service providing mathematical operations with multiple implementations for benchmarking.
    /// Each operation has at least two different implementations to compare performance.
    /// </summary>
    public class MathService
    {
        /// <summary>
        /// Simple addition operation (Version 1).
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <returns>Sum of a and b</returns>
        public double AddV1(double a, double b)
        {
            return a + b;
        }

        /// <summary>
        /// Simple addition operation (Version 2).
        /// Alternative implementation for comparison.
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <returns>Sum of a and b</returns>
        public double AddV2(double a, double b)
        {
            return a + b;
        }

        /// <summary>
        /// Calculates factorial using recursive approach.
        /// </summary>
        /// <param name="n">Non-negative integer</param>
        /// <returns>Factorial of n</returns>
        /// <exception cref="ArgumentException">Thrown when n is negative</exception>
        public long FactorialRecursive(int n)
        {
            if (n < 0)
                throw new ArgumentException("Factorial is not defined for negative numbers.", nameof(n));

            if (n == 0 || n == 1)
                return 1;

            return n * FactorialRecursive(n - 1);
        }

        /// <summary>
        /// Calculates factorial using iterative approach.
        /// </summary>
        /// <param name="n">Non-negative integer</param>
        /// <returns>Factorial of n</returns>
        /// <exception cref="ArgumentException">Thrown when n is negative</exception>
        public long FactorialIterative(int n)
        {
            if (n < 0)
                throw new ArgumentException("Factorial is not defined for negative numbers.", nameof(n));

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }

            return result;
        }

        /// <summary>
        /// Determines if a number is prime using basic approach.
        /// Checks all numbers up to n-1.
        /// </summary>
        /// <param name="n">Integer to check</param>
        /// <returns>True if n is prime, false otherwise</returns>
        public bool IsPrimeBasic(int n)
        {
            if (n < 2)
                return false;

            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Determines if a number is prime using optimized approach.
        /// Only checks divisors up to the square root of n.
        /// </summary>
        /// <param name="n">Integer to check</param>
        /// <returns>True if n is prime, false otherwise</returns>
        public bool IsPrimeOptimized(int n)
        {
            if (n < 2)
                return false;

            if (n == 2)
                return true;

            if (n % 2 == 0)
                return false;

            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Calculates power using Math.Pow.
        /// </summary>
        /// <param name="baseValue">Base number</param>
        /// <param name="exponent">Exponent</param>
        /// <returns>Result of baseValue raised to the power of exponent</returns>
        public double PowerMath(double baseValue, double exponent)
        {
            return Math.Pow(baseValue, exponent);
        }

        /// <summary>
        /// Calculates power using loop-based multiplication.
        /// </summary>
        /// <param name="baseValue">Base number</param>
        /// <param name="exponent">Exponent (non-negative integer)</param>
        /// <returns>Result of baseValue raised to the power of exponent</returns>
        /// <exception cref="ArgumentException">Thrown when exponent is negative</exception>
        public double PowerLoop(double baseValue, int exponent)
        {
            if (exponent < 0)
                throw new ArgumentException("Exponent must be non-negative.", nameof(exponent));

            if (exponent == 0)
                return 1.0;

            double result = 1.0;
            for (int i = 0; i < exponent; i++)
            {
                result *= baseValue;
            }

            return result;
        }
    }
}
