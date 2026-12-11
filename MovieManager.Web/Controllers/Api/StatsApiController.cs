using MovieManager.Web.Dtos;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers.Api
{
    [ApiController]
    [Route("api/stats")]
    [Produces("application/json")]
    public class StatsApiController : ControllerBase
    {
        private readonly IStatsService _stats;

        public StatsApiController(IStatsService stats) => _stats = stats;

        /// <summary>GET /api/stats - everything the dashboard needs, in one call.</summary>
        [HttpGet]
        public async Task<ActionResult<StatsDto>> Get() => Ok(await _stats.GetDashboardAsync());
    }
}
