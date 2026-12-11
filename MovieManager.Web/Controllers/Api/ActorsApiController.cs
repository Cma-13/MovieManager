using MovieManager.Web.Dtos;
using MovieManager.Web.Models;
using MovieManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MovieManager.Web.Controllers.Api
{
    [ApiController]
    [Route("api/actors")]
    [Produces("application/json")]
    public class ActorsApiController : ControllerBase
    {
        private readonly IActorService _actors;

        public ActorsApiController(IActorService actors) => _actors = actors;

        [HttpGet]
        public async Task<ActionResult<List<ActorDto>>> GetAll([FromQuery] string? search)
            => Ok(await _actors.GetAllDtoAsync(search));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ActorDto>> GetById(int id)
        {
            var actor = await _actors.GetDtoByIdAsync(id);
            return actor is null ? NotFound(new { message = "Actor not found." }) : Ok(actor);
        }

        [HttpPost]
        public async Task<ActionResult<ActorDto>> Create([FromBody] ActorUpsertDto dto)
        {
            var created = await _actors.CreateAsync(new Actor
            {
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth,
                BirthCity = dto.BirthCity,
                BirthCountry = dto.BirthCountry,
                HeightInches = dto.HeightInches,
                Biography = dto.Biography,
                Gender = dto.Gender,
                NetWorth = dto.NetWorth
            });

            var result = await _actors.GetDtoByIdAsync(created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ActorDto>> Update(int id, [FromBody] ActorUpsertDto dto)
        {
            var ok = await _actors.UpdateAsync(id, new Actor
            {
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth,
                BirthCity = dto.BirthCity,
                BirthCountry = dto.BirthCountry,
                HeightInches = dto.HeightInches,
                Biography = dto.Biography,
                Gender = dto.Gender,
                NetWorth = dto.NetWorth
            });

            if (!ok) return NotFound(new { message = "Actor not found." });
            return Ok(await _actors.GetDtoByIdAsync(id));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var ok = await _actors.DeleteAsync(id);
                return ok ? NoContent() : NotFound(new { message = "Actor not found." });
            }
            catch (InvalidOperationException ex)
            {
                // 409 Conflict: the delete is blocked by the Restrict foreign key.
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
