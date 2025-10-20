using Microsoft.EntityFrameworkCore;
using WebRelationShip.Models;

namespace WebRelationShip.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Capital> Capitals { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    // Configuration de la relation un-à-un entre Country et Capital
        //    modelBuilder.Entity<Country>()
        //        .HasOne(c => c.Capital)
        //        .WithOne(ca => ca.Country)
        //        .HasForeignKey<Capital>(ca => ca.CountryId);
        //}
    }
}
