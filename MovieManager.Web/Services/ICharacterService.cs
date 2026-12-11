using MovieManager.Web.Dtos;
using MovieManager.Web.Models;

namespace MovieManager.Web.Services
{
    public interface ICharacterService
    {
        Task<List<Character>> GetAllAsync();
        Task<List<CharacterDto>> GetAllDtoAsync();
        Task<Character?> GetByIdAsync(int id);
        Task<CharacterDto?> GetDtoByIdAsync(int id);
        Task<Character> CreateAsync(Character character);
        Task<bool> UpdateAsync(int id, Character updated);
        Task<bool> DeleteAsync(int id);
    }
}
