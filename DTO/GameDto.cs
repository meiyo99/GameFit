namespace GameFit.DTO
{
    public class GameDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public string Platform { get; set; } = null!;
        public DateTime ReleaseDate { get; set; }
        public string Developer { get; set; } = null!;
        public string Publisher { get; set; } = null!;
        public decimal Price { get; set; }
        public decimal AverageRating { get; set; }
        public string? ImageUrl { get; set; }
        public List<string> FitnessCategories { get; set; } = new List<string>();
        public int ReviewCount { get; set; }
    }

    public class GameCreateUpdateDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public string Platform { get; set; } = null!;
        public DateTime ReleaseDate { get; set; }
        public string Developer { get; set; } = null!;
        public string Publisher { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public List<int> FitnessCategoryIds { get; set; } = new List<int>();
    }
}