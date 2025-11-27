using Microsoft.AspNetCore.Mvc;
using NutriFlow.Dtos;
using NutriFlow.Services;

namespace NutriFlow.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticsService _service;

        public StatisticsController(IStatisticsService service)
        {
            _service = service;
        }

        [HttpGet("users/count")]
        public async Task<IActionResult> CountAll()
        {
            var count = await _service.CountAllUsersAsync();
            return Ok(ApiResponse<int>.Ok(count, "Total users count"));
        }

        [HttpGet("users/count/active")]
        public async Task<IActionResult> CountActive([FromQuery] bool isActive = true)
        {
            var count = await _service.CountUsersByActiveAsync(isActive);
            return Ok(ApiResponse<int>.Ok(count, isActive ? "Active users count" : "Inactive users count"));
        }

        [HttpGet("users/summary")]
        public async Task<IActionResult> Summary()
        {
            var stats = await _service.GetUserStatisticsAsync();
            return Ok(ApiResponse<StatisticsResponse>.Ok(stats, "User statistics"));
        }
    }
}
