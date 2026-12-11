using System.ComponentModel.DataAnnotations;

namespace MovieManager.Web.Dtos
{
    /// <summary>
    /// What the API sends back for a movie. A separate shape from the entity
    /// so navigation properties never cause a circular JSON loop
    /// (Movie -> Characters -> Movie -> ...).
    /// </summary>
    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public double? Rating { get; set; }
        public decimal? Budget { get; set; }
        public decimal? Gross { get; set; }
        public decimal Profit { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int? Runtime { get; set; }
        public string? Summary { get; set; }
        public int CharacterCount { get; set; }
    }

    /// <summary>What the API accepts when creating or updating a movie.</summary>
    public class MovieUpsertDto
    {
        [Required(ErrorMessage = "Title can't be empty")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10")]
        public double? Rating { get; set; }

        [Range(0, 1e15, ErrorMessage = "Budget must be between 0 and 1,000,000,000,000,000")]
        public decimal? Budget { get; set; }

        [Range(0, 1e15, ErrorMessage = "Gross must be between 0 and 1,000,000,000,000,000")]
        public decimal? Gross { get; set; }

        public DateTime? ReleaseDate { get; set; }

        [Required(ErrorMessage = "Genre can't be empty")]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;

        [Range(1, 500, ErrorMessage = "Runtime must be between 1 and 500 minutes")]
        public int? Runtime { get; set; }

        [StringLength(1000)]
        public string? Summary { get; set; }
    }
}
