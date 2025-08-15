namespace GameFit.DTO
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string MemberId { get; set; } = null!;
        public string MemberName { get; set; } = null!;
        public int GameId { get; set; }
        public string GameTitle { get; set; } = null!;
        public int Rating { get; set; }
        public string ReviewText { get; set; } = null!;
        public DateTime DateWritten { get; set; }
        public bool IsModerated { get; set; }
    }

    public class ReviewCreateDto
    {
        public int GameId { get; set; }
        public int Rating { get; set; }
        public string ReviewText { get; set; } = null!;
    }

    public class ReviewUpdateDto
    {
        public int Rating { get; set; }
        public string ReviewText { get; set; } = null!;
    }
}