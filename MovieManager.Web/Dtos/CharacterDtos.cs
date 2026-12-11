using System.ComponentModel.DataAnnotations;

namespace MovieManager.Web.Dtos
{
    public class CharacterDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public int ActorId { get; set; }
        public string ActorName { get; set; } = string.Empty;
        public string CharacterName { get; set; } = string.Empty;
        public decimal? Pay { get; set; }
        public int? Screentime { get; set; }
    }

    public class CharacterUpsertDto
    {
        [Required(ErrorMessage = "Please choose a movie")]
        public int MovieId { get; set; }

        [Required(ErrorMessage = "Please choose an actor")]
        public int ActorId { get; set; }

        [Required(ErrorMessage = "Character Name is required")]
        [StringLength(100)]
        public string CharacterName { get; set; } = string.Empty;

        [Range(0, 1e15, ErrorMessage = "Pay must be between 0 and 1,000,000,000,000,000")]
        public decimal? Pay { get; set; }

        [Range(1, 1000, ErrorMessage = "Screentime must be between 1 and 1000 minutes")]
        public int? Screentime { get; set; }
    }
}
