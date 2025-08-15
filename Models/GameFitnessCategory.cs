namespace GameFit.Models
{
    public class GameFitnessCategory
    {
        public int GameId { get; set; }
        public Game Game { get; set; } = null!;

        public int FitnessCategoryId { get; set; }
        public FitnessCategory FitnessCategory { get; set; } = null!;
    }
}