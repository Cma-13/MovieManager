using System.ComponentModel.DataAnnotations;

namespace MovieManager.Web.Models
{
    /// <summary>
    /// A film. Parent entity: one Movie has many Characters (roles).
    /// </summary>
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title can't be empty")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10")]
        public double? Rating { get; set; }

        // Money is stored as decimal(18,2) so cents are exact (no floating-point drift).
        [Range(0, 1e15, ErrorMessage = "Budget must be between 0 and 1,000,000,000,000,000")]
        public decimal? Budget { get; set; }

        [Range(0, 1e15, ErrorMessage = "Gross must be between 0 and 1,000,000,000,000,000")]
        public decimal? Gross { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Release Date")]
        public DateTime? ReleaseDate { get; set; }

        [Required(ErrorMessage = "Genre can't be empty")]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;

        [Range(1, 500, ErrorMessage = "Runtime must be between 1 and 500 minutes")]
        public int? Runtime { get; set; }

        [StringLength(1000)]
        public string? Summary { get; set; }

        /// <summary>Navigation property: the roles that belong to this movie.</summary>
        public ICollection<Character> Characters { get; set; } = new List<Character>();

        /// <summary>Not stored in the database - computed for reporting.</summary>
        public decimal Profit => (Gross ?? 0) - (Budget ?? 0);
    }
}
