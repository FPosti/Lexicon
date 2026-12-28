using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Movie.Core.Entities;
using Movie.Data.Identity;

namespace Movie.Data;

// IdentityDbContext lägger till tabellerna för användare och roller (AspNetUsers, AspNetRoles och så vidare).
public class MovieApiContext(DbContextOptions<MovieApiContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{
    // Via DbSet kan EF Core läsa och skriva poster i databasen.
    public DbSet<VideoMovie> Movies { get; set; } = default!;
    public DbSet<MovieDetails> MovieDetails { get; set; } = default!;
    public DbSet<Review> Reviews { get; set; } = default!;
    public DbSet<Actor> Actors { get; set; } = default!;
    public DbSet<MovieActor> MovieActors { get; set; } = default!;
    public DbSet<Director> Directors { get; set; } = default!;
    public DbSet<Country> Countries { get; set; } = default!;
    public DbSet<Genre> Genres { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Lagra budgeten med två decimaler i SQL Server.
        modelBuilder.Entity<MovieDetails>()
            .Property(details => details.Budget)
            .HasPrecision(18, 2);

        // Filmens id och skådespelarens id bildar nyckeln tillsammans.
        modelBuilder.Entity<MovieActor>()
            .HasKey(ma => new { ma.MovieId, ma.ActorId });

        modelBuilder.Entity<MovieActor>()
            .HasOne(ma => ma.Movie)
            .WithMany(m => m.MovieActors)
            .HasForeignKey(ma => ma.MovieId);

        modelBuilder.Entity<MovieActor>()
            .HasOne(ma => ma.Actor)
            .WithMany(a => a.MovieActors)
            .HasForeignKey(ma => ma.ActorId);

        // Filmen finns kvar om regissören eller landet tas bort. Kopplingen sätts då till null.
        modelBuilder.Entity<VideoMovie>()
            .HasOne(m => m.Director)
            .WithMany(d => d.Movies)
            .HasForeignKey(m => m.DirectorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<VideoMovie>()
            .HasOne(m => m.Country)
            .WithMany(c => c.Movies)
            .HasForeignKey(m => m.CountryId)
            .OnDelete(DeleteBehavior.SetNull);

        // Varje film kräver en genre. Därför kan en genre som används inte tas bort.
        modelBuilder.Entity<VideoMovie>()
            .HasOne(movie => movie.Genre)
            .WithMany(genre => genre.Movies)
            .HasForeignKey(movie => movie.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
