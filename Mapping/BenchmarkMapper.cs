using System.Reflection;
using BenchmarkComparison.DTOs;

namespace BenchmarkComparison.Mapping
{
    /// <summary>
    /// Maps reflected methods into reusable DTOs.
    /// </summary>
    public interface IBenchmarkMapper
    {
        DiscoveredMethodDto Map(MethodInfo method);
    }

    /// <summary>
    /// Default object mapper for reflected methods.
    /// </summary>
    public sealed class BenchmarkMapper : IBenchmarkMapper
    {
        public DiscoveredMethodDto Map(MethodInfo method)
        {
            var parameters = method.GetParameters()
                .Select(parameter => new MethodParameterDto
                {
                    Name = parameter.Name ?? string.Empty,
                    Type = parameter.ParameterType.Name,
                    HasDefaultValue = parameter.HasDefaultValue
                })
                .ToList();

            return new DiscoveredMethodDto
            {
                Name = method.Name,
                Signature = BuildSignature(method),
                ReturnType = method.ReturnType.Name,
                DeclaringType = method.DeclaringType?.Name ?? string.Empty,
                IsStatic = method.IsStatic,
                Parameters = parameters
            };
        }

        private static string BuildSignature(MethodInfo method)
        {
            var parameterList = string.Join(", ", method.GetParameters().Select(parameter => $"{parameter.ParameterType.Name} {parameter.Name}"));
            return $"{method.Name}({parameterList})";
        }
    }
}
