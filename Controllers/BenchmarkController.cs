using BenchmarkComparison.DTOs;
using BenchmarkComparison.Services;
using BenchmarkComparison.Validators;
using Microsoft.AspNetCore.Mvc;

namespace BenchmarkComparison.Controllers
{
    /// <summary>
    /// Exposes generic benchmark framework capabilities through the web API.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public sealed class BenchmarkController : ControllerBase
    {
        private readonly IMethodDiscoveryService _discoveryService;
        private readonly IBenchmarkGenerationService _generationService;
        private readonly IBenchmarkExecutionService _executionService;
        private readonly IBenchmarkResultAnalysisService _analysisService;
        private readonly IBenchmarkRequestValidator _validator;

        public BenchmarkController(
            IMethodDiscoveryService discoveryService,
            IBenchmarkGenerationService generationService,
            IBenchmarkExecutionService executionService,
            IBenchmarkResultAnalysisService analysisService,
            IBenchmarkRequestValidator validator)
        {
            _discoveryService = discoveryService;
            _generationService = generationService;
            _executionService = executionService;
            _analysisService = analysisService;
            _validator = validator;
        }

        /// <summary>
        /// Discovers public instance methods for a target type.
        /// </summary>
        /// <param name="request">The request containing the target type name and optional filters.</param>
        /// <returns>A list of discovered methods.</returns>
        [HttpPost("discover")]
        public ActionResult<BenchmarkDiscoveryResponseDto> Discover([FromBody] BenchmarkRequestDto request)
        {
            var validation = _validator.Validate(request);
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors);
            }

            var response = _discoveryService.Discover(request.TargetTypeName!, request.AssemblyName, request.MethodName);
            return Ok(response);
        }

        /// <summary>
        /// Generates a benchmark plan from a target type.
        /// </summary>
        /// <param name="request">The request with type information and template selection.</param>
        /// <returns>A generated benchmark plan.</returns>
        [HttpPost("plan")]
        public ActionResult<BenchmarkPlanDto> GeneratePlan([FromBody] BenchmarkRequestDto request)
        {
            var validation = _validator.Validate(request);
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors);
            }

            var response = _generationService.GeneratePlan(request.TargetTypeName!, request.MethodName, request.TemplateId ?? "default", request.SelectedMethodNames);
            return Ok(response);
        }

        /// <summary>
        /// Executes a reflected benchmark pass for a target type.
        /// </summary>
        /// <param name="request">The request describing the benchmark execution.</param>
        /// <returns>A benchmark execution result.</returns>
        [HttpPost("execute")]
        public ActionResult<BenchmarkExecutionResultDto> Execute([FromBody] BenchmarkRequestDto request)
        {
            var validation = _validator.Validate(request);
            if (!validation.IsValid)
            {
                return BadRequest(validation.Errors);
            }

            var response = _executionService.Execute(request.TargetTypeName!, request.MethodName, request.TemplateId ?? "default", request.SelectedMethodNames);
            return Ok(response);
        }

        /// <summary>
        /// Produces a text summary of benchmark execution results.
        /// </summary>
        /// <param name="result">The execution result to analyze.</param>
        /// <returns>A summary string.</returns>
        [HttpPost("analyze")]
        public ActionResult<string> Analyze([FromBody] BenchmarkExecutionResultDto result)
        {
            return Ok(_analysisService.Analyze(result));
        }
    }
}
