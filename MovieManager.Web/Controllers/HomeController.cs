using System.Diagnostics;
using MovieManager.Web.Models;
using MovieManager.Web.Services;
using MovieManager.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IStatsService _stats;

        public HomeController(ILogger<HomeController> logger, IStatsService stats)
        {
            _logger = logger;
            _stats = stats;
        }

        public async Task<IActionResult> Index()
        {
            var stats = await _stats.GetDashboardAsync();

            // {MovieCount} etc. are named structured fields, not just text
            // glued into a string — Grafana/Loki can filter and graph on
            // these values directly, e.g. "show me MovieCount over time".
            _logger.LogInformation(
                "Dashboard loaded: {MovieCount} movies, {ActorCount} actors, {RoleCount} roles",
                stats.MovieCount, stats.ActorCount, stats.CharacterCount);

            return View(new DashboardViewModel { Stats = stats });
        }

        public IActionResult Privacy() => View();

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            _logger.LogError("Unhandled error occurred. RequestId: {RequestId}", requestId);

            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}
