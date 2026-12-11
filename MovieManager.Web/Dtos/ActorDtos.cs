using System.ComponentModel.DataAnnotations;

namespace MovieManager.Web.Dtos
{
    public class ActorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? BirthCity { get; set; }
        public string? BirthCountry { get; set; }
        public int? HeightInches { get; set; }
        public string? Biography { get; set; }
        public string Gender { get; set; } = string.Empty;
        public decimal? NetWorth { get; set; }
        public int CharacterCount { get; set; }
    }

    public class ActorUpsertDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        [StringLength(100)]
        public string? BirthCity { get; set; }

        [StringLength(100)]
        public string? BirthCountry { get; set; }

        [Range(20, 100, ErrorMessage = "Height must be between 20 and 100 inches")]
        public int? HeightInches { get; set; }

        [StringLength(1000)]
        public string? Biography { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Range(0, 1e15, ErrorMessage = "Net Worth must be between 0 and 1,000,000,000,000,000")]
        public decimal? NetWorth { get; set; }
    }
}
