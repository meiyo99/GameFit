using System.ComponentModel.DataAnnotations;

namespace GameFit.Models
{
    public class FitnessCategory
    {
        public int Id { get; set; }

        [Required]
        public CategoryType CategoryName { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = null!;

        public ICollection<GameFitnessCategory> GameFitnessCategories { get; set; } = new List<GameFitnessCategory>();
    }

    public enum CategoryType
    {
        Cardio = 1,
        Strength = 2,
        SportsSimulation = 3,
        Yoga = 4,
        Balance = 5,
        Flexibility = 6
    }
}