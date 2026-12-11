using MovieManager.Web.Models;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers
{
    public class ActorController : Controller
    {
        private readonly IActorService _actors;

        public ActorController(IActorService actors) => _actors = actors;

        [HttpGet]
        public async Task<IActionResult> ActorList(string? search)
        {
            ViewData["Search"] = search;
            return View(await _actors.GetAllAsync(search));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var actor = await _actors.GetByIdAsync(id);
            if (actor is null) return NotFound();
            return View(actor);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Actor actor)
        {
            if (!ModelState.IsValid) return View(actor);

            await _actors.CreateAsync(actor);
            TempData["Success"] = $"{actor.Name} was added.";
            return RedirectToAction(nameof(ActorList));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _actors.GetByIdAsync(id);
            if (actor is null) return NotFound();
            return View(actor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Actor updatedActor)
        {
            if (!ModelState.IsValid) return View(updatedActor);

            var ok = await _actors.UpdateAsync(id, updatedActor);
            if (!ok) return NotFound();

            TempData["Success"] = $"{updatedActor.Name} was updated.";
            return RedirectToAction(nameof(ActorList));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var actor = await _actors.GetByIdAsync(id);
            if (actor is null) return NotFound();
            return View(actor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var ok = await _actors.DeleteAsync(id);
                TempData[ok ? "Success" : "Error"] = ok
                    ? "Actor deleted."
                    : "That actor no longer exists.";
            }
            catch (InvalidOperationException ex)
            {
                // Raised when the actor is still cast in a role.
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(ActorList));
        }
    }
}
