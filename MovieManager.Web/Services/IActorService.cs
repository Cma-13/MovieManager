using MovieManager.Web.Dtos;
using MovieManager.Web.Models;

namespace MovieManager.Web.Services
{
    public interface IActorService
    {
        Task<List<Actor>> GetAllAsync(string? search = null);
        Task<List<ActorDto>> GetAllDtoAsync(string? search = null);
        Task<Actor?> GetByIdAsync(int id);
        Task<ActorDto?> GetDtoByIdAsync(int id);
        Task<Actor> CreateAsync(Actor actor);
        Task<bool> UpdateAsync(int id, Actor updated);

        /// <summary>
        /// Returns false when the actor does not exist, and throws
        /// InvalidOperationException when the actor still has roles
        /// (the FK uses DeleteBehavior.Restrict).
        /// </summary>
        Task<bool> DeleteAsync(int id);
    }
}
