using MovieManager.Web.Models;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers
{
    /// <summary>
    /// Server-rendered CRUD screens for Movies (Razor views) — this is the
    /// actual UI. Controllers/Api/MoviesApiController exposes the same data
    /// as JSON at /api/movies for testing with any HTTP client.
    /// </summary>
    public class MoviesController : Controller
    {
        private readonly IMovieService _movies;

        public MoviesController(IMovieService movies) => _movies = movies;

        // GET /Movies/MovieList  -> READ (list)
        [HttpGet]
        public async Task<IActionResult> MovieList(string? search)
        {
            ViewData["Search"] = search;
            return View(await _movies.GetAllAsync(search));
        }

        // GET /Movies/Details/5  -> READ (single, with cast)
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie is null) return NotFound();
            return View(movie);
        }

        // GET /Movies/Create -> show the empty form
        [HttpGet]
        public IActionResult Create() => View();

        // POST /Movies/Create -> CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (!ModelState.IsValid) return View(movie);

            await _movies.CreateAsync(movie);
            TempData["Success"] = $"\"{movie.Title}\" was added.";
            return RedirectToAction(nameof(MovieList));
        }

        // GET /Movies/Edit/5 -> show the pre-filled form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie is null) return NotFound();
            return View(movie);
        }

        // POST /Movies/Edit/5 -> UPDATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie updatedMovie)
        {
            if (!ModelState.IsValid) return View(updatedMovie);

            var ok = await _movies.UpdateAsync(id, updatedMovie);
            if (!ok) return NotFound();

            TempData["Success"] = $"\"{updatedMovie.Title}\" was updated.";
            return RedirectToAction(nameof(MovieList));
        }

        // GET /Movies/Delete/5 -> confirmation page.
        // Deleting is NOT done here: a GET must never change data.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie is null) return NotFound();
            return View(movie);
        }

        // POST /Movies/Delete/5 -> DELETE
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _movies.DeleteAsync(id);
            TempData[ok ? "Success" : "Error"] = ok
                ? "Movie deleted, along with its roles."
                : "That movie no longer exists.";

            return RedirectToAction(nameof(MovieList));
        }
    }
}
