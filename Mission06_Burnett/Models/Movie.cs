using System.ComponentModel.DataAnnotations;

namespace Mission06_Burnett.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public string Director { get; set; }

        [Required]
        public string Rating { get; set; }

        // Optional fields - no [Required] tag needed 
        public bool Edited { get; set; }

        public string? LentTo { get; set; } 

        [MaxLength(25)] // Requirement for character limit 
        public string? Notes { get; set; }
    }
}