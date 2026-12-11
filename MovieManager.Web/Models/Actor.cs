using System.ComponentModel.DataAnnotations;

namespace MovieManager.Web.Models
{
    /// <summary>
    /// A performer. Parent entity: one Actor has many Characters (roles).
    /// </summary>
    public class Actor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(100)]
        [Display(Name = "Birth City")]
        public string? BirthCity { get; set; }

        [StringLength(100)]
        [Display(Name = "Birth Country")]
        public string? BirthCountry { get; set; }

        [Range(20, 100, ErrorMessage = "Height must be between 20 and 100 inches")]
        [Display(Name = "Height (inches)")]
        public int? HeightInches { get; set; }

        [StringLength(1000)]
        public string? Biography { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Range(0, 1e15, ErrorMessage = "Net Worth must be between 0 and 1,000,000,000,000,000")]
        [Display(Name = "Net Worth")]
        public decimal? NetWorth { get; set; }

        /// <summary>Navigation property: the roles this actor has played.</summary>
        public ICollection<Character> Characters { get; set; } = new List<Character>();
    }
}
