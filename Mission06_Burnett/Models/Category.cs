using System.ComponentModel.DataAnnotations;

namespace Mission06_Burnett.Models
{
    public class Category
    {
        [Key]
        [Required]
        public int CategoryId { get; set; }

        [Required]
        public string? CategoryName { get; set; }

        // Navigation property: One category can have a list of many movies
        public ICollection<Movie>? Movies { get; set; }
    }
}