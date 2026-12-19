using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Data
{
   
    public class ApplicationDbContext : DbContext
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action" },
                new Genre { Id = 2, Name = "Drame" },
                new Genre { Id = 3, Name = "Comédie" });

            
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Name = "Inception", GenreId = 1 },
                new Movie { Id = 2, Name = "The Matrix", GenreId = 1 },
                new Movie { Id = 3, Name = "Interstellar", GenreId = 2 },
                new Movie { Id = 4, Name = "Blade Runner 2049", GenreId = 1 },
                new Movie { Id = 5, Name = "Forrest Gump", GenreId = 2 },
                new Movie { Id = 6, Name = "Le Fabuleux Destin d'Amélie Poulain", GenreId = 3 },
                new Movie { Id = 7, Name = "Intouchables", GenreId = 3 },
                new Movie { Id = 8, Name = "Gladiator", GenreId = 1 },
                new Movie { Id = 9, Name = "Les Évadés", GenreId = 2 },
                new Movie { Id = 10, Name = "La Grande Vadrouille", GenreId = 3 },
                new Movie { Id = 11, Name = "Mad Max: Fury Road", GenreId = 1 },
                new Movie { Id = 12, Name = "Le Dîner de cons", GenreId = 3 });
        }
    }
}
