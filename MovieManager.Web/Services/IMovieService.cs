using MovieManager.Web.Dtos;
using MovieManager.Web.Models;

namespace MovieManager.Web.Services
{
    /// <summary>
    /// All movie data access lives behind this interface so controllers never
    /// touch the DbContext directly. Registered in Program.cs with
    /// builder.Services.AddScoped&lt;IMovieService, MovieService&gt;().
    /// </summary>
    public interface IMovieService
    {
        Task<List<Movie>> GetAllAsync(string? search = null);
        Task<List<MovieDto>> GetAllDtoAsync(string? search = null);
        Task<Movie?> GetByIdAsync(int id);
        Task<MovieDto?> GetDtoByIdAsync(int id);
        Task<Movie> CreateAsync(Movie movie);
        Task<bool> UpdateAsync(int id, Movie updated);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
