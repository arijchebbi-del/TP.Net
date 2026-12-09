using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;
using System.Text.Json;
using System.Security.Policy;

namespace AspCoreFirstApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            //Lecture du fichier JSON pour les Genres
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genre.json");
            var genres = JsonSerializer.Deserialize<List<Genre>>(
                File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<Genre>();

            mb.Entity<Genre>().HasData(genres);

            mb.Entity<Movie>().HasData(
                new Movie { Id = 1, Name = "Inception", GenreId = 3, IsAvailable = true },
                new Movie { Id = 2, Name = "Gladiator", GenreId = 1, IsAvailable = true },
                new Movie { Id = 3, Name = "Interstellar", GenreId = 3, IsAvailable = true }
            );
        }
    }
}