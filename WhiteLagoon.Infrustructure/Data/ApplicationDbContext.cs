using Microsoft.EntityFrameworkCore;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Infrustructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Villa> Villas { get; set; } // Replace 'Villa' with your actual entity class

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            // Additional configuration if needed
            modelBuilder.Entity<Villa>().HasData(
                new Villa
                {
                    Id = 1,
                    Name = "Royal Villa",
                    Description = "A luxurious villa with stunning sea views.",
                    Price = 500.0,
                    Occupancy = 4,
                    Sqft = 550,
                    ImageUrl = "https://placehold.co/600x400",
                    CreatedDate = DateTime.Now
                },
                new Villa
                {
                    Id = 2,
                    Name = "Premium Pool Villa",
                    Description = "A premium villa with a private pool and modern amenities.",
                    Price = 300.0,
                    Occupancy = 4,
                    Sqft = 550,
                    ImageUrl = "https://placehold.co/600x401",
                    CreatedDate = DateTime.Now
                },
                new Villa
                {
                    Id = 3,
                    Name = "Luxury Pool Villa",
                    Description = "A luxurious villa with a private pool and elegant design.",
                    Price = 200.0,
                    Occupancy = 4,
                    Sqft = 550,
                    ImageUrl = "https://placehold.co/600x402",
                    CreatedDate = DateTime.Now
                }
            );
        }

    }
}
