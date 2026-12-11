using MovieManager.Web.Dtos;

namespace MovieManager.Web.ViewModels
{
    /// <summary>
    /// Carries everything the Home dashboard view renders. A view model exists
    /// so the view binds to one object instead of several ViewBag entries.
    /// </summary>
    public class DashboardViewModel
    {
        public StatsDto Stats { get; set; } = new();
    }
}
