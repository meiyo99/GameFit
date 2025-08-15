using GameFit.Models;

namespace GameFit.DTO
{
    public class FitnessCategoryDto
    {
        public int Id { get; set; }
        public CategoryType CategoryName { get; set; }
        public string Description { get; set; } = null!;
        public int GameCount { get; set; }
    }

    public class FitnessCategoryCreateUpdateDto
    {
        public CategoryType CategoryName { get; set; }
        public string Description { get; set; } = null!;
    }
}