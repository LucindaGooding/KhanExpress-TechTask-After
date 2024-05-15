using KhanExpress.SPA.Entities;
using Microsoft.EntityFrameworkCore;

namespace KhanExpress.SPA.Database
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base()
        {
            Database.EnsureCreated();
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : this()
        {

        }

        public DbSet<Curry> Curries { get; set; }
        public DbSet<Rice> Rice { get; set; }
        public DbSet<Naan> Naan { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseInMemoryDatabase("InMemDb");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Curry>().HasData(
                new Curry
                {
                    Id = 1,
                    Name = "Beef Madras",
                    ImageUrl = "madras.jpg",
                    Price = 5.00m,
                    SpiceLevel = Enums.SpiceLevel.Hot
                },
                new Curry
                {
                    Id = 2,
                    Name = "Chicken Biryani",
                    ImageUrl = "biryani.png",
                    Price = 7.00m,
                    SpiceLevel = Enums.SpiceLevel.Mild
                },
                new Curry
                {
                    Id = 3,
                    Name = "Vegetable Rogan Josh",
                    ImageUrl = "roganJosh.png",
                    Price = 5.00m,
                    SpiceLevel = Enums.SpiceLevel.Spicy,
                    IsVegetarian = true
                });

            modelBuilder.Entity<Rice>().HasData(
                new Rice
                {
                    Id = 1,
                    Name = "Pilau",
                    ImageUlr = "pilau.jpg",
                    Price = 3.50m,
                    IsVegetarian = true
                },
                new Rice
                {
                    Id = 2,
                    Name = "Egg Fried",
                    ImageUlr = "eggFried.jpg",
                    Price = 3.50m
                },
                new Rice
                {
                    Id = 3,
                    Name = "Keema",
                    ImageUlr = "keemaRice.jpg",
                    Price = 5.00m
                });

            modelBuilder.Entity<Naan>().HasData(
                new Naan
                {
                    Id = 1,
                    Name = "Gluten Free",
                    ImageUrl = "plain.png",
                    Price = 3.50m,
                    IsVegetarian = true,
                    IsGlutenFree = true,
                },
                new Naan
                {
                    Id = 2,
                    Name = "Peshwari",
                    ImageUrl = "peshwari.jpg",
                    Price = 4.50m,
                    IsVegetarian = true
                },
                new Naan
                {
                    Id = 3,
                    Name = "Cheese",
                    ImageUrl = "cheese.jpg",
                    Price = 4.00m,
                    IsVegetarian = true
                });
        }
    }
}
