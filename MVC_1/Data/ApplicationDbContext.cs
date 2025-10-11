using Microsoft.EntityFrameworkCore;
using MVC_1.Models;

namespace MVC_1.Data
{
    public class ApplicationDbContext : DbContext

    {
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Server=.;Database=MVC_1;Trusted_Connection=True;TrustServerCertificate=True");
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<Category>().HasData(
        //        new Category { Id = 1, Name = "Category 1" },
        //        new Category { Id = 2, Name = "Category 2" },
        //        new Category { Id = 3, Name = "Category 3" }
        //        );
        //}

    }
}