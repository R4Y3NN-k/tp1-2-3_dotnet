using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data
{
    // Listes statiques en mémoire (pas encore de base de données dans ce TP).
    public static class StaticData
    {
        public static readonly List<Movie> Movies = new()
        {
            new Movie { Id = 1, Name = "Inception" },
            new Movie { Id = 2, Name = "The Matrix" },
            new Movie { Id = 3, Name = "Interstellar" },
            new Movie { Id = 4, Name = "Blade Runner 2049" },
        };

        public static readonly List<Customer> Customers = new()
        {
            new Customer { Id = 1, Name = "Ali Ben Salah", ReservedMovieIds = new() { 1, 3 } },
            new Customer { Id = 2, Name = "Sarra Trabelsi", ReservedMovieIds = new() { 1 } },
            new Customer { Id = 3, Name = "Youssef Gharbi", ReservedMovieIds = new() { 2, 4 } },
            new Customer { Id = 4, Name = "Amira Jebali", ReservedMovieIds = new() { 1, 2, 3 } },
        };
    }
}
