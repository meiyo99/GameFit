using System.ComponentModel.DataAnnotations;

namespace GameFit.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Genre { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Platform { get; set; } = null!;

        [Required]
        public DateTime ReleaseDate { get; set; }

        [Required]
        [StringLength(200)]
        public string Developer { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string Publisher { get; set; } = null!;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, 5)]
        public decimal AverageRating { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<GameFitnessCategory> GameFitnessCategories { get; set; } = new List<GameFitnessCategory>();
    }
}