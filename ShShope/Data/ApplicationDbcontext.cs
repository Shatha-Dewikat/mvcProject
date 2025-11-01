using Microsoft.EntityFrameworkCore;
using ShShope.Models;

namespace ShShope.Data
{
    public class ApplicationDbcontext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(
                "Server=db31206.public.databaseasp.net; Database=db31206; User Id=db31206; Password=Tc3@p#K2Rn9!; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True; "
            );
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Mobiles" },
                new Category { Id = 2, Name = "Tablets" },
                new Category { Id = 3, Name = "Laptops" }
            );
        }
    }
}
