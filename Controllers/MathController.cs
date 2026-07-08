using Microsoft.AspNetCore.Mvc;

namespace BenchmarkComparison.Controllers
{
    /// <summary>
    /// Legacy compatibility controller placeholder.
    /// The generic framework exposes its capabilities through BenchmarkController.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public sealed class MathController : ControllerBase
    {
        /// <summary>
        /// Provides a simple health-style response so the route remains available.
        /// </summary>
        [HttpGet]
        public ActionResult<string> Get()
        {
            return Ok("Generic benchmark framework is active. Use /api/benchmark for discovery, planning, and execution.");
        }
    }
}
