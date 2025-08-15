using GameFit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GameFit.Data
{
    public class GameFitDbContext : IdentityDbContext<Member>
    {
        public GameFitDbContext(DbContextOptions<GameFitDbContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Gym> Gyms { get; set; }
        public DbSet<FitnessCategory> FitnessCategories { get; set; }
        public DbSet<GameFitnessCategory> GameFitnessCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<GameFitnessCategory>()
                .HasKey(gfc => new { gfc.GameId, gfc.FitnessCategoryId });

            builder.Entity<GameFitnessCategory>()
                .HasOne(gfc => gfc.Game)
                .WithMany(g => g.GameFitnessCategories)
                .HasForeignKey(gfc => gfc.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<GameFitnessCategory>()
                .HasOne(gfc => gfc.FitnessCategory)
                .WithMany(fc => fc.GameFitnessCategories)
                .HasForeignKey(gfc => gfc.FitnessCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.Member)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.Game)
                .WithMany(g => g.Reviews)
                .HasForeignKey(r => r.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Member>()
                .HasOne(m => m.Gym)
                .WithMany(g => g.Members)
                .HasForeignKey(m => m.GymId)
                .OnDelete(DeleteBehavior.SetNull);


            builder.Entity<Review>()
                .HasIndex(r => new { r.MemberId, r.GameId })
                .IsUnique();

            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            builder.Entity<FitnessCategory>().HasData(
                new FitnessCategory { Id = 1, CategoryName = CategoryType.Cardio, Description = "Cardiovascular exercises and activities" },
                new FitnessCategory { Id = 2, CategoryName = CategoryType.Strength, Description = "Strength training and muscle building exercises" },
                new FitnessCategory { Id = 3, CategoryName = CategoryType.SportsSimulation, Description = "Sports simulation games and activities" },
                new FitnessCategory { Id = 4, CategoryName = CategoryType.Yoga, Description = "Yoga and mindfulness exercises" },
                new FitnessCategory { Id = 5, CategoryName = CategoryType.Balance, Description = "Balance and coordination exercises" },
                new FitnessCategory { Id = 6, CategoryName = CategoryType.Flexibility, Description = "Flexibility and stretching exercises" }
            );

            builder.Entity<Gym>().HasData(
                new Gym { Id = 1, Name = "FitLife Gym", Address = "123 Fitness St", City = "Toronto", Phone = "416-555-0001", Email = "info@fitlife.com", MembershipFee = 99.99m },
                new Gym { Id = 2, Name = "PowerHouse Fitness", Address = "456 Strength Ave", City = "Toronto", Phone = "416-555-0002", Email = "contact@powerhouse.com", MembershipFee = 129.99m },
                new Gym { Id = 3, Name = "Zen Wellness Center", Address = "789 Mindful Blvd", City = "Toronto", Phone = "416-555-0003", Email = "hello@zenwellness.com", MembershipFee = 89.99m }
            );

            builder.Entity<Game>().HasData(
                new Game { Id = 1, Title = "Ring Fit Adventure", Description = "Adventure RPG game that incorporates fitness exercises", Genre = "Fitness RPG", Platform = "Nintendo Switch", ReleaseDate = new DateTime(2019, 10, 18), Developer = "Nintendo EPD", Publisher = "Nintendo", AverageRating = 4.5m, ImageUrl = "/images/ringfit.jpg" },
                new Game { Id = 2, Title = "Just Dance 2024", Description = "Dance fitness game with popular songs", Genre = "Dance", Platform = "Multiple", ReleaseDate = new DateTime(2023, 11, 21), Developer = "Ubisoft Paris", Publisher = "Ubisoft", AverageRating = 4.2m, ImageUrl = "/images/justdance.jpg" },
                new Game { Id = 3, Title = "Wii Fit U", Description = "Comprehensive fitness game with balance board", Genre = "Fitness", Platform = "Wii U", ReleaseDate = new DateTime(2013, 10, 31), Developer = "Nintendo EPD", Publisher = "Nintendo", AverageRating = 4.0m, ImageUrl = "/images/wiifitu.jpg" },
                new Game { Id = 4, Title = "Fitness Boxing", Description = "Boxing workout game with rhythm elements", Genre = "Boxing", Platform = "Nintendo Switch", ReleaseDate = new DateTime(2018, 12, 20), Developer = "Imagineer", Publisher = "Nintendo", AverageRating = 3.8m, ImageUrl = "/images/fitnessboxing.jpg" },
                new Game { Id = 5, Title = "Yoga Master", Description = "Virtual yoga instructor with guided sessions", Genre = "Yoga", Platform = "Multiple", ReleaseDate = new DateTime(2022, 3, 15), Developer = "Wellness Games", Publisher = "Mindful Entertainment", AverageRating = 4.1m, ImageUrl = "/images/yogamaster.jpg" }
            );

            builder.Entity<GameFitnessCategory>().HasData(
                new GameFitnessCategory { GameId = 1, FitnessCategoryId = 1 },
                new GameFitnessCategory { GameId = 1, FitnessCategoryId = 2 },
                new GameFitnessCategory { GameId = 2, FitnessCategoryId = 1 },
                new GameFitnessCategory { GameId = 3, FitnessCategoryId = 5 },
                new GameFitnessCategory { GameId = 3, FitnessCategoryId = 6 },
                new GameFitnessCategory { GameId = 4, FitnessCategoryId = 1 },
                new GameFitnessCategory { GameId = 4, FitnessCategoryId = 2 },
                new GameFitnessCategory { GameId = 5, FitnessCategoryId = 4 },
                new GameFitnessCategory { GameId = 5, FitnessCategoryId = 6 }
            );
        }
    }
}