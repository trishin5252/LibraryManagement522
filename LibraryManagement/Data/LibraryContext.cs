using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=LibraryManagementDb2026;Trusted_Connection=True;"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Country).HasMaxLength(50);
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(200);
            });

            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ISBN).IsRequired().HasMaxLength(20);
                entity.Property(e => e.PublishYear).IsRequired();
                entity.Property(e => e.QuantityInStock).IsRequired();

                entity.HasMany(e => e.Authors)
                      .WithMany(a => a.Books)
                      .UsingEntity<Dictionary<string, object>>(
                          "BookAuthors",
                          j => j.HasOne<Author>().WithMany().HasForeignKey("AuthorId"),
                          j => j.HasOne<Book>().WithMany().HasForeignKey("BookId"),
                          j => { j.HasKey("BookId", "AuthorId"); });

                entity.HasMany(e => e.Genres)
                      .WithMany(g => g.Books)
                      .UsingEntity<Dictionary<string, object>>(
                          "BookGenres",
                          j => j.HasOne<Genre>().WithMany().HasForeignKey("GenreId"),
                          j => j.HasOne<Book>().WithMany().HasForeignKey("BookId"),
                          j => { j.HasKey("BookId", "GenreId"); });
            });
        }
    }
}