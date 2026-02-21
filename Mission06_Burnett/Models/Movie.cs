using System.ComponentModel.DataAnnotations;

namespace Mission06_Burnett.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; } // Ordinal 0

        [Required]
        public int CategoryId { get; set; } // Ordinal 1

        [Required]
        public string Title { get; set; } // Ordinal 2

        [Required]
        [Range(1888, 2100)]
        public int Year { get; set; } // Ordinal 3

        [Required]
        public string? Director { get; set; } // Ordinal 4

        [Required]
        public string? Rating { get; set; } // Ordinal 5

        [Required]
        public bool Edited { get; set; } // Ordinal 6

        public string? LentTo { get; set; } // Ordinal 7

        [Required]
        public bool CopiedToPlex { get; set; } // Ordinal 8

        [MaxLength(25)]
        public string? Notes { get; set; } // Ordinal 9

        // Navigation property
        public Category? Category { get; set; }
    }
}