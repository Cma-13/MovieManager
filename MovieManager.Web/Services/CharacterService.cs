using MovieManager.Web.Data;
using MovieManager.Web.Dtos;
using MovieManager.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MovieManager.Web.Services
{
    public class CharacterService : ICharacterService
    {
        private readonly AppDbContext _context;

        public CharacterService(AppDbContext context) => _context = context;

        // Include() pulls the related Movie and Actor rows in the same query,
        // so the list can show real names instead of raw ID numbers.
        public async Task<List<Character>> GetAllAsync() =>
            await _context.Characters
                .AsNoTracking()
                .Include(c => c.Movie)
                .Include(c => c.Actor)
                .OrderBy(c => c.Id)
                .ToListAsync();

        public async Task<List<CharacterDto>> GetAllDtoAsync() =>
            await _context.Characters
                .AsNoTracking()
                .OrderBy(c => c.Id)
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

        public async Task<Character?> GetByIdAsync(int id) =>
            await _context.Characters
                .Include(c => c.Movie)
                .Include(c => c.Actor)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<CharacterDto?> GetDtoByIdAsync(int id) =>
            await _context.Characters
                .AsNoTracking()
                .Where(c => c.Id == id)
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
                .FirstOrDefaultAsync();

        /// <summary>
        /// True when the same actor is already cast as the same character in the
        /// same movie. The database enforces this with a unique index; checking
        /// first lets the app show a friendly message instead of crashing.
        /// </summary>
        private async Task<bool> DuplicateExistsAsync(int movieId, int actorId, string characterName, int? excludeId = null) =>
            await _context.Characters.AnyAsync(c =>
                c.MovieId == movieId &&
                c.ActorId == actorId &&
                c.CharacterName == characterName &&
                (excludeId == null || c.Id != excludeId));

        public async Task<Character> CreateAsync(Character character)
        {
            if (await DuplicateExistsAsync(character.MovieId, character.ActorId, character.CharacterName))
            {
                throw new InvalidOperationException(
                    $"That actor is already cast as \"{character.CharacterName}\" in this movie.");
            }

            _context.Characters.Add(character);
            await _context.SaveChangesAsync();
            return character;
        }

        public async Task<bool> UpdateAsync(int id, Character updated)
        {
            var character = await _context.Characters.FindAsync(id);
            if (character is null) return false;

            if (await DuplicateExistsAsync(updated.MovieId, updated.ActorId, updated.CharacterName, id))
            {
                throw new InvalidOperationException(
                    $"That actor is already cast as \"{updated.CharacterName}\" in this movie.");
            }

            character.MovieId = updated.MovieId;
            character.ActorId = updated.ActorId;
            character.CharacterName = updated.CharacterName;
            character.Pay = updated.Pay;
            character.Screentime = updated.Screentime;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var character = await _context.Characters.FindAsync(id);
            if (character is null) return false;

            _context.Characters.Remove(character);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
