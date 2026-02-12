using Microsoft.EntityFrameworkCore;

namespace Mission06_Burnett.Models
{
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data for 3 favorite movies
            modelBuilder.Entity<Movie>().HasData(
                new Movie { MovieId = 1, Category = "Action", Title = "Batman Begins", Year = 2005, Director = "Christopher Nolan", Rating = "PG-13", Edited = false },
                new Movie { MovieId = 2, Category = "Comedy", Title = "Nacho Libre", Year = 2006, Director = "Jared Hess", Rating = "PG", Edited = false },
                new Movie { MovieId = 3, Category = "Drama", Title = "The Prestige", Year = 2006, Director = "Christopher Nolan", Rating = "PG-13", Edited = false }
            );
        }
    }
}