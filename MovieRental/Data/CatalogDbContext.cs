using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MovieRental.Models;

namespace MovieRental.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options)
        : base(options) { }
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Movie>()
            .Property(m => m.RowVersion)
            .IsRowVersion();
        // Seed Genres
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "Seed",
            "genres.json"
        );

        var genres = JsonSerializer.Deserialize<List<Genre>>(
            File.ReadAllText(path),
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        ) ?? new List<Genre>();

        modelBuilder.Entity<Genre>().HasData(genres);

        // Movie Seed
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "The Dark Knight", GenreId = 1 },
            new Movie { Id = 2, Name = "Inception", GenreId = 1 },
            new Movie { Id = 3, Name = "Titanic", GenreId = 2 },
            new Movie { Id = 4, Name = "The Godfather", GenreId = 2 },
            new Movie { Id = 5, Name = "Mr Bean", GenreId = 3 }
        );
    }
}