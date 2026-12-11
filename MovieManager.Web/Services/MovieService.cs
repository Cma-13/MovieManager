using MovieManager.Web.Data;
using MovieManager.Web.Dtos;
using MovieManager.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MovieManager.Web.Services
{
    public class MovieService : IMovieService
    {
        private readonly AppDbContext _context;

        public MovieService(AppDbContext context) => _context = context;

        public async Task<List<Movie>> GetAllAsync(string? search = null)
        {
            var query = _context.Movies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.Title.Contains(search) || m.Genre.Contains(search));
            }

            return await query.OrderBy(m => m.Id).ToListAsync();
        }

        public async Task<List<MovieDto>> GetAllDtoAsync(string? search = null)
        {
            var query = _context.Movies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.Title.Contains(search) || m.Genre.Contains(search));
            }

            return await query
                .OrderBy(m => m.Id)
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
        }

        public async Task<Movie?> GetByIdAsync(int id) =>
            await _context.Movies
                .Include(m => m.Characters)
                    .ThenInclude(c => c.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<MovieDto?> GetDtoByIdAsync(int id) =>
            await _context.Movies
                .AsNoTracking()
                .Where(m => m.Id == id)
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
                .FirstOrDefaultAsync();

        public async Task<Movie> CreateAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<bool> UpdateAsync(int id, Movie updated)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie is null) return false;

            movie.Title = updated.Title;
            movie.Rating = updated.Rating;
            movie.Budget = updated.Budget;
            movie.Gross = updated.Gross;
            movie.ReleaseDate = updated.ReleaseDate;
            movie.Genre = updated.Genre;
            movie.Runtime = updated.Runtime;
            movie.Summary = updated.Summary;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie is null) return false;

            // Characters are removed automatically (cascade delete).
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _context.Movies.AnyAsync(m => m.Id == id);
    }
}
