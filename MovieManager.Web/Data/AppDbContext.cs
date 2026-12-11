using MovieManager.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MovieManager.Web.Data
{
    /// <summary>
    /// The EF Core "session" with the database. Every DbSet becomes a table.
    ///
    /// Inherits IdentityDbContext&lt;IdentityUser&gt; instead of plain DbContext so
    /// the login tables (AspNetUsers, AspNetRoles, AspNetUserClaims, ...) live in
    /// the SAME database as Movies/Actors/Characters, created by the SAME set of
    /// migrations. There is only ever one database and one context in this app.
    /// </summary>
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Actor> Actors => Set<Actor>();
        public DbSet<Character> Characters => Set<Character>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Movie ----------------------------------------------------
            modelBuilder.Entity<Movie>(entity =>
            {
                entity.ToTable("Movies");
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Title).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Genre).IsRequired().HasMaxLength(50);
                entity.Property(m => m.Summary).HasMaxLength(1000);
                entity.Property(m => m.Budget).HasPrecision(18, 2);
                entity.Property(m => m.Gross).HasPrecision(18, 2);

                // Profit is a C# computed property, not a column.
                entity.Ignore(m => m.Profit);

                // Searching/sorting by title is the most common query.
                entity.HasIndex(m => m.Title);
            });

            // ---- Actor ----------------------------------------------------
            modelBuilder.Entity<Actor>(entity =>
            {
                entity.ToTable("Actors");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Gender).IsRequired().HasMaxLength(10);
                entity.Property(a => a.BirthCity).HasMaxLength(100);
                entity.Property(a => a.BirthCountry).HasMaxLength(100);
                entity.Property(a => a.Biography).HasMaxLength(1000);
                entity.Property(a => a.NetWorth).HasPrecision(18, 2);

                entity.HasIndex(a => a.Name);
            });

            // ---- Character (junction table) -------------------------------
            modelBuilder.Entity<Character>(entity =>
            {
                entity.ToTable("Characters");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.CharacterName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Pay).HasPrecision(18, 2);

                // One Movie -> many Characters.
                // Deleting a movie deletes its roles (a role cannot exist
                // without the film it appears in).
                entity.HasOne(c => c.Movie)
                      .WithMany(m => m.Characters)
                      .HasForeignKey(c => c.MovieId)
                      .OnDelete(DeleteBehavior.Cascade);

                // One Actor -> many Characters.
                // Restrict: you must remove an actor's roles before deleting
                // the actor, so cast history is never silently destroyed.
                entity.HasOne(c => c.Actor)
                      .WithMany(a => a.Characters)
                      .HasForeignKey(c => c.ActorId)
                      .OnDelete(DeleteBehavior.Restrict);

                // The same actor cannot be cast twice as the same character
                // in the same film.
                entity.HasIndex(c => new { c.MovieId, c.ActorId, c.CharacterName })
                      .IsUnique();
            });
        }
    }
}
