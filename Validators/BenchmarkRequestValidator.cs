using BenchmarkComparison.DTOs;
using BenchmarkComparison.Models;

namespace BenchmarkComparison.Validators
{
    /// <summary>
    /// Validates incoming benchmark requests before discovery, planning, or execution occurs.
    /// </summary>
    public interface IBenchmarkRequestValidator
    {
        ValidationResult Validate(BenchmarkRequestDto request);
    }

    /// <summary>
    /// Default request validator for the generic benchmark framework.
    /// </summary>
    public sealed class BenchmarkRequestValidator : IBenchmarkRequestValidator
    {
        public ValidationResult Validate(BenchmarkRequestDto request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.TargetTypeName))
            {
                errors.Add("A target type name is required.");
            }

            if (request.SelectedMethodNames.Count > 0 && request.SelectedMethodNames.Count < 2)
            {
                errors.Add("Select at least two methods to benchmark.");
            }

            return new ValidationResult
            {
                IsValid = errors.Count == 0,
                Errors = errors
            };
        }
    }
}
