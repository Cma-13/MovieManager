using MovieManager.Web.Dtos;
using MovieManager.Web.Models;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers.Api
{
    [ApiController]
    [Route("api/characters")]
    [Produces("application/json")]
    public class CharactersApiController : ControllerBase
    {
        private readonly ICharacterService _characters;

        public CharactersApiController(ICharacterService characters) => _characters = characters;

        [HttpGet]
        public async Task<ActionResult<List<CharacterDto>>> GetAll()
            => Ok(await _characters.GetAllDtoAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CharacterDto>> GetById(int id)
        {
            var character = await _characters.GetDtoByIdAsync(id);
            return character is null ? NotFound(new { message = "Role not found." }) : Ok(character);
        }

        [HttpPost]
        public async Task<ActionResult<CharacterDto>> Create([FromBody] CharacterUpsertDto dto)
        {
            Character created;
            try
            {
                created = await _characters.CreateAsync(new Character
                {
                    MovieId = dto.MovieId,
                    ActorId = dto.ActorId,
                    CharacterName = dto.CharacterName,
                    Pay = dto.Pay,
                    Screentime = dto.Screentime
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }

            var result = await _characters.GetDtoByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CharacterDto>> Update(int id, [FromBody] CharacterUpsertDto dto)
        {
            bool ok;
            try
            {
                ok = await _characters.UpdateAsync(id, new Character
                {
                    MovieId = dto.MovieId,
                    ActorId = dto.ActorId,
                    CharacterName = dto.CharacterName,
                    Pay = dto.Pay,
                    Screentime = dto.Screentime
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }

            if (!ok) return NotFound(new { message = "Role not found." });
            return Ok(await _characters.GetDtoByIdAsync(id));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _characters.DeleteAsync(id);
            return ok ? NoContent() : NotFound(new { message = "Role not found." });
        }
    }
}
