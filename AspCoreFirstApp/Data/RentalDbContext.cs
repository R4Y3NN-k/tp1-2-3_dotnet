using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Data
{
    
    public class RentalDbContext : DbContext
    {
        public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Rental> Rentals => Set<Rental>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.HasDefaultSchema("rental");

            
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Ali Ben Salah" },
                new Customer { Id = 2, Name = "Sarra Trabelsi" },
                new Customer { Id = 3, Name = "Youssef Gharbi" },
                new Customer { Id = 4, Name = "Amira Jebali" });

            
            modelBuilder.Entity<Rental>().HasIndex(r => r.MovieId);
        }
    }
}
