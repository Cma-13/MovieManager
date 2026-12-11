using MovieManager.Web.Data;
using MovieManager.Web.Dtos;
using MovieManager.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MovieManager.Web.Services
{
    public class ActorService : IActorService
    {
        private readonly AppDbContext _context;

        public ActorService(AppDbContext context) => _context = context;

        public async Task<List<Actor>> GetAllAsync(string? search = null)
        {
            var query = _context.Actors.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a => a.Name.Contains(search));
            }

            return await query.OrderBy(a => a.Id).ToListAsync();
        }

        public async Task<List<ActorDto>> GetAllDtoAsync(string? search = null)
        {
            var query = _context.Actors.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a => a.Name.Contains(search));
            }

            return await query
                .OrderBy(a => a.Id)
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    DateOfBirth = a.DateOfBirth,
                    BirthCity = a.BirthCity,
                    BirthCountry = a.BirthCountry,
                    HeightInches = a.HeightInches,
                    Biography = a.Biography,
                    Gender = a.Gender,
                    NetWorth = a.NetWorth,
                    CharacterCount = a.Characters.Count
                })
                .ToListAsync();
        }

        public async Task<Actor?> GetByIdAsync(int id) =>
            await _context.Actors
                .Include(a => a.Characters)
                    .ThenInclude(c => c.Movie)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<ActorDto?> GetDtoByIdAsync(int id) =>
            await _context.Actors
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    DateOfBirth = a.DateOfBirth,
                    BirthCity = a.BirthCity,
                    BirthCountry = a.BirthCountry,
                    HeightInches = a.HeightInches,
                    Biography = a.Biography,
                    Gender = a.Gender,
                    NetWorth = a.NetWorth,
                    CharacterCount = a.Characters.Count
                })
                .FirstOrDefaultAsync();

        public async Task<Actor> CreateAsync(Actor actor)
        {
            _context.Actors.Add(actor);
            await _context.SaveChangesAsync();
            return actor;
        }

        public async Task<bool> UpdateAsync(int id, Actor updated)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor is null) return false;

            actor.Name = updated.Name;
            actor.DateOfBirth = updated.DateOfBirth;
            actor.BirthCity = updated.BirthCity;
            actor.BirthCountry = updated.BirthCountry;
            actor.HeightInches = updated.HeightInches;
            actor.Biography = updated.Biography;
            actor.Gender = updated.Gender;
            actor.NetWorth = updated.NetWorth;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor is null) return false;

            var roleCount = await _context.Characters.CountAsync(c => c.ActorId == id);
            if (roleCount > 0)
            {
                throw new InvalidOperationException(
                    $"{actor.Name} is still cast in {roleCount} role(s). Remove those roles first.");
            }

            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
