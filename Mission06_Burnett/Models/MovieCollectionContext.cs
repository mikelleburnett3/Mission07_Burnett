using Microsoft.EntityFrameworkCore;

namespace Mission06_Burnett.Models
{
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options)
        {
        }

        // This DbSet allows you to See, Update, and Delete movies from the new database
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }

        // Note: OnModelCreating is removed because you are now using the 
        // full pre-built JoelHiltonMovieCollection database.
    }
}