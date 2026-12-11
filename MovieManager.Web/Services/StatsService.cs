using MovieManager.Web.Data;
using MovieManager.Web.Dtos;
using Microsoft.EntityFrameworkCore;

namespace MovieManager.Web.Services
{
    /// <summary>
    /// Builds the aggregate numbers for the dashboard. Kept separate from the
    /// CRUD services because it only reads and only joins.
    /// </summary>
    public class StatsService : IStatsService
    {
        private readonly AppDbContext _context;

        public StatsService(AppDbContext context) => _context = context;

        public async Task<StatsDto> GetDashboardAsync()
        {
            var movies = await _context.Movies
                .AsNoTracking()
                .Select(m => new MovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Rating = m.Rating,
                    Budget = m.Budget,
                    Gross = m.Gross,
                    Profit = (m.Gross ?? 0) - (m.Budget ?? 0),
                    ReleaseDate = m.ReleaseDate,
                    Genre = m.Genre,
                    Runtime = m.Runtime,
                    Summary = m.Summary,
                    CharacterCount = m.Characters.Count
                })
                .ToListAsync();

            var highestPaid = await _context.Characters
                .AsNoTracking()
                .OrderByDescending(c => c.Pay)
                .Take(5)
                .Select(c => new CharacterDto
                {
                    Id = c.Id,
                    MovieId = c.MovieId,
                    MovieTitle = c.Movie!.Title,
                    ActorId = c.ActorId,
                    ActorName = c.Actor!.Name,
                    CharacterName = c.CharacterName,
                    Pay = c.Pay,
                    Screentime = c.Screentime
                })
                .ToListAsync();

            return new StatsDto
            {
                MovieCount = movies.Count,
                ActorCount = await _context.Actors.CountAsync(),
                CharacterCount = await _context.Characters.CountAsync(),
                TotalBudget = movies.Sum(m => m.Budget ?? 0),
                TotalGross = movies.Sum(m => m.Gross ?? 0),
                AverageRating = movies.Count == 0 ? 0 : Math.Round(movies.Average(m => m.Rating ?? 0), 2),
                TopProfitable = movies.OrderByDescending(m => m.Profit).Take(5).ToList(),
                BiggestLosses = movies.OrderBy(m => m.Profit).Take(5).ToList(),
                HighestPaidRoles = highestPaid,
                GenreBreakdown = movies
                    .GroupBy(m => m.Genre)
                    .Select(g => new GenreSlice { Genre = g.Key, Count = g.Count() })
                    .OrderByDescending(g => g.Count)
                    .ToList()
            };
        }
    }
}
