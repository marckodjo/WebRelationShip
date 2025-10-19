using Microsoft.EntityFrameworkCore;
using WebRelationShip.Models;

namespace WebRelationShip.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    // Configuration de la relation un-à-plusieurs entre Author et Book
        //    modelBuilder.Entity<Book>()
        //        .HasOne(b => b.Author) // Un livre a un auteur
        //        .WithMany(a => a.Books) // Un auteur a plusieurs livres
        //        .HasForeignKey(b => b.AuthorId)
        //        .IsRequired(); // La clé étrangère
        //    base.OnModelCreating(modelBuilder);
        //}


    }
}
