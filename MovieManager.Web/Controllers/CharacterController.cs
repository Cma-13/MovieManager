using MovieManager.Web.Models;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MovieManager.Web.Controllers
{
    public class CharacterController : Controller
    {
        private readonly ICharacterService _characters;
        private readonly IMovieService _movies;
        private readonly IActorService _actors;

        public CharacterController(
            ICharacterService characters,
            IMovieService movies,
            IActorService actors)
        {
            _characters = characters;
            _movies = movies;
            _actors = actors;
        }

        /// <summary>
        /// Fills ViewBag with dropdown lists so the form shows movie titles and
        /// actor names instead of asking the user to type raw ID numbers.
        /// </summary>
        private async Task LoadPickListsAsync(int? movieId = null, int? actorId = null)
        {
            var movies = await _movies.GetAllAsync();
            var actors = await _actors.GetAllAsync();

            ViewBag.Movies = new SelectList(movies, nameof(Movie.Id), nameof(Movie.Title), movieId);
            ViewBag.Actors = new SelectList(actors, nameof(Actor.Id), nameof(Actor.Name), actorId);
        }

        [HttpGet]
        public async Task<IActionResult> CharacterList() =>
            View(await _characters.GetAllAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadPickListsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Character character)
        {
            if (!ModelState.IsValid)
            {
                await LoadPickListsAsync(character.MovieId, character.ActorId);
                return View(character);
            }

            try
            {
                await _characters.CreateAsync(character);
            }
            catch (InvalidOperationException ex)
            {
                // Same actor + same character + same movie already exists.
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadPickListsAsync(character.MovieId, character.ActorId);
                return View(character);
            }

            TempData["Success"] = $"\"{character.CharacterName}\" was added.";
            return RedirectToAction(nameof(CharacterList));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var character = await _characters.GetByIdAsync(id);
            if (character is null)
            {
                TempData["Error"] = "Character not found.";
                return RedirectToAction(nameof(CharacterList));
            }

            await LoadPickListsAsync(character.MovieId, character.ActorId);
            return View(character);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Character updatedCharacter)
        {
            if (!ModelState.IsValid)
            {
                await LoadPickListsAsync(updatedCharacter.MovieId, updatedCharacter.ActorId);
                return View(updatedCharacter);
            }

            bool ok;
            try
            {
                ok = await _characters.UpdateAsync(id, updatedCharacter);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadPickListsAsync(updatedCharacter.MovieId, updatedCharacter.ActorId);
                return View(updatedCharacter);
            }

            if (!ok)
            {
                TempData["Error"] = "Character not found.";
                return RedirectToAction(nameof(CharacterList));
            }

            TempData["Success"] = $"\"{updatedCharacter.CharacterName}\" was updated.";
            return RedirectToAction(nameof(CharacterList));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var character = await _characters.GetByIdAsync(id);
            if (character is null) return NotFound();
            return View(character);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _characters.DeleteAsync(id);
            TempData[ok ? "Success" : "Error"] = ok
                ? "Role deleted."
                : "That role no longer exists.";

            return RedirectToAction(nameof(CharacterList));
        }
    }
}
