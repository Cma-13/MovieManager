using MovieManager.Web.Dtos;

namespace MovieManager.Web.Services
{
    public interface IStatsService
    {
        Task<StatsDto> GetDashboardAsync();
    }
}
