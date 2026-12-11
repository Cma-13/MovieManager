using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieManager.Web.Models
{
    /// <summary>
    /// A role: the junction between Movie and Actor, carrying its own data
    /// (character name, pay, screentime). This turns the many-to-many
    /// "actors appear in movies" into two one-to-many relationships.
    /// </summary>
    public class Character
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please choose a movie")]
        [Display(Name = "Movie")]
        public int MovieId { get; set; }

        /// <summary>Foreign key navigation to the parent Movie.</summary>
        [ForeignKey(nameof(MovieId))]
        public Movie? Movie { get; set; }

        [Required(ErrorMessage = "Please choose an actor")]
        [Display(Name = "Actor")]
        public int ActorId { get; set; }

        /// <summary>Foreign key navigation to the parent Actor.</summary>
        [ForeignKey(nameof(ActorId))]
        public Actor? Actor { get; set; }

        [Required(ErrorMessage = "Character Name is required")]
        [StringLength(100)]
        [Display(Name = "Character Name")]
        public string CharacterName { get; set; } = string.Empty;

        [Range(0, 1e15, ErrorMessage = "Pay must be between 0 and 1,000,000,000,000,000")]
        public decimal? Pay { get; set; }

        [Range(1, 1000, ErrorMessage = "Screentime must be between 1 and 1000 minutes")]
        [Display(Name = "Screentime (min)")]
        public int? Screentime { get; set; }
    }
}
