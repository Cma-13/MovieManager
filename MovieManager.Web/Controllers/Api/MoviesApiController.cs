using MovieManager.Web.Dtos;
using MovieManager.Web.Models;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers.Api
{
    /// <summary>
    /// JSON endpoints for movies, testable with any HTTP client (Postman, curl, etc.).
    /// Base route: /api/movies
    /// </summary>
    [ApiController]
    [Route("api/movies")]
    [Produces("application/json")]
    public class MoviesApiController : ControllerBase
    {
        private readonly IMovieService _movies;

        public MoviesApiController(IMovieService movies) => _movies = movies;

        /// <summary>GET /api/movies?search=inception</summary>
        [HttpGet]
        public async Task<ActionResult<List<MovieDto>>> GetAll([FromQuery] string? search)
            => Ok(await _movies.GetAllDtoAsync(search));

        /// <summary>GET /api/movies/5</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MovieDto>> GetById(int id)
        {
            var movie = await _movies.GetDtoByIdAsync(id);
            return movie is null ? NotFound(new { message = "Movie not found." }) : Ok(movie);
        }

        /// <summary>POST /api/movies</summary>
        [HttpPost]
        public async Task<ActionResult<MovieDto>> Create([FromBody] MovieUpsertDto dto)
        {
            var created = await _movies.CreateAsync(new Movie
            {
                Title = dto.Title,
                Rating = dto.Rating,
                Budget = dto.Budget,
                Gross = dto.Gross,
                ReleaseDate = dto.ReleaseDate,
                Genre = dto.Genre,
                Runtime = dto.Runtime,
                Summary = dto.Summary
            });

            var result = await _movies.GetDtoByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, result);
        }

        /// <summary>PUT /api/movies/5</summary>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<MovieDto>> Update(int id, [FromBody] MovieUpsertDto dto)
        {
            var ok = await _movies.UpdateAsync(id, new Movie
            {
                Title = dto.Title,
                Rating = dto.Rating,
                Budget = dto.Budget,
                Gross = dto.Gross,
                ReleaseDate = dto.ReleaseDate,
                Genre = dto.Genre,
                Runtime = dto.Runtime,
                Summary = dto.Summary
            });

            if (!ok) return NotFound(new { message = "Movie not found." });
            return Ok(await _movies.GetDtoByIdAsync(id));
        }

        /// <summary>DELETE /api/movies/5</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _movies.DeleteAsync(id);
            return ok ? NoContent() : NotFound(new { message = "Movie not found." });
        }
    }
}
