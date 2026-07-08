namespace BenchmarkComparison.Helpers
{
    /// <summary>
    /// Provides helper methods for working with type names in the generic framework.
    /// </summary>
    public static class TypeNameHelper
    {
        public static string NormalizeTypeName(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
        }
    }
}
